# Companion Sync Protocol v1

This document describes the desktop endpoint implemented in Reloaders WorkShop. The desktop database remains authoritative; the phone exchanges a limited JSON snapshot and submits operations rather than reading or writing the `.rwd` file.

## Pairing and connection

- Pair one phone from **Tools > Companion Sync**. The desktop displays a 128-bit random secret as 32 hexadecimal characters. Enter it into the phone immediately; the desktop stores a DPAPI-protected copy for the current Windows user and does not display it again.
- Re-pairing replaces the secret, increments the pairing epoch, clears operation receipts, and resumes a paused sync state. Unpairing revokes the existing secret.
- Both devices must be on the same trusted local network. The desktop listens on TCP port `47831` on its IPv4 interfaces while the listener is started. Allow the application through Windows Firewall on private networks only.
- The client sends ASCII `RWS1` followed by a 16-byte client nonce. The server replies with a 16-byte server nonce. The parties derive separate encryption and authentication keys from the pairing secret and both nonces using HMAC-SHA256.
- Subsequent frames have a 4-byte big-endian body length followed by a 16-byte IV, AES-CBC/PKCS7 ciphertext, and a 32-byte HMAC-SHA256. The MAC covers direction, a per-direction sequence number, IV, and ciphertext. Encrypted bodies are limited to 1 MiB for client frames and 16 MiB for server frames (the 4-byte prefix is additional); the JSON payload must fit after padding and authentication overhead. A bad MAC, replayed sequence, or malformed frame terminates the connection.
- The first encrypted server frame is a `hello` object with `protocol`, `databaseId`, `epoch`, `paused`, and `reason`. The client must stop and require user review if the protocol, database ID, or epoch is unexpected, or if `paused` is true.
- One client is served at a time. Socket send and receive timeouts are 15 seconds. The listener stops when the user stops it or exits the desktop application.

The transport authenticates possession of the pairing secret; it is not TLS and does not protect against a compromised phone or a local-network attacker who already has the secret. Pair only on a trusted network, do not share the secret, and stop the listener when it is not needed.

## Framing and messages

Each encrypted frame contains one UTF-8 JSON object. The client sends:

```json
{"cmd":"snapshot"}
```

The server replies with `{"ok":true,"snapshot":{...}}`. The snapshot contains:

- `protocol`, `databaseId`, `epoch`, and UTC `generated` timestamp.
- `batches`: batch `id`, `userId`, loaded date, load components, firearm, load measurements, notes, archive state, and tests. Optional `shortLoad`, `shortBullet`, `shortCase`, `shortPowder`, and `shortPrimer` are display-only; use the corresponding full field when absent. A test includes a `primary` flag, date, firearm, location, round count, shot count, muzzle velocity, best group, range, and notes.
- `ammo`: stable-within-this-database `key`, description, optional display-only `shortDescription`, caliber, manufacturer, part number, type, batch ID, reload/archive flags, quantity on hand, and `canRecord`. Short names never affect the key.
- `firearms`: unambiguous desktop firearm display names.

Values use desktop units: temperature °F, altitude ft, pressure inHg, humidity 0–1, wind speed mph, wind direction degrees, group size inches, range yards, and velocity fps. Dates are `yyyy-MM-dd`; the snapshot's `generated` value is UTC ISO 8601.

The client submits changes in a batch of at most 50 operations:

```json
{"cmd":"apply","ops":[{"id":"phone-generated-unique-id","type":"addBatchNote","batchId":123,"text":"Observed a cold-bore shift","createdAt":"2026-12-03T09:00:00Z"}]}
```

Operation IDs must be 8–64 ASCII letters, digits, hyphens, or underscores. The client must retain every operation until it receives a result and retry with the **same ID** after an uncertain connection failure.

Supported operations:

- `addBatchNote`: `batchId`, required `text` (maximum 4,000 characters), and optional round-trip `createdAt`. Notes append to existing desktop notes.
- `addBatchTest`: `batchId` and a `test` object. Supported fields are `testDate` (`yyyy-MM-dd`), `firearm`, `location`, `suppressed`, `temperature`, `altitude`, `pressure`, `humidity`, `windSpeed`, `windDirection`, `numRounds`, `bestGroup`, `bestGroupRange`, `notes`, `manualMeanVelocity`, `manualStdDev`, `manualExtremeSpread`, and `shots`. Each shot supports `muzzleVelocity`, `pressure`, `misfire`, and `squib`. Tests append; the first test is primary only when the batch has no tests already.
- `recordFired`: `ammoKey`, positive integer `quantity`, required `location`, and `date`. The desktop creates a Fired inventory transaction and recalculates inventory.

Apply replies contain a `results` array, one result per input operation, with `id`, `status`, and optional `reason`. Statuses are `applied`, `duplicate`, `conflict`, `rejected`, `paused`, `busy`, or `error`. Conflicts are not applied; the client must show the reason and require review. The desktop reports `busy` while a modal desktop dialog is open. A top-level response with `ok:false` rejects a command or reports a paused/busy endpoint. `{"cmd":"bye"}` closes the connection.

## Recovery and limitations

- Before pairing and each request, the desktop compares the live database SHA-256 fingerprint with the fingerprint stored in the sidecar. A mismatch pauses sync. Restore through the application also pauses sync. Re-pair only after reviewing the restored database and phone's pending operations.
- Before applying an operation, its ID is written to the sidecar as pending. The database is atomically replaced from a fully serialized temporary file, retaining a `.prev` copy; only afterward is the receipt and new fingerprint stored. If the application restarts with a pending ID, sync pauses for review rather than replaying it automatically.
- Receipts currently retain the most recent 10,000 applied operation IDs. A client should preserve pending operations and avoid treating old, unacknowledged IDs as safe to replay indefinitely.
- Batch IDs and ammo keys are meaningful only with the same `databaseId` and `epoch`. Ammo keys are descriptive composites, so the desktop refuses changes when a key is ambiguous.
- This version does not provide a desktop conflict-review dialog or offline phone queue UI; clients must retain operations and present conflicts for review. In-process state and the sidecar are separate from the `.rwd` file. A database and its sidecar restored together from the same older copy cannot always be distinguished from their original state; the restore workflow and manual review remain important.
