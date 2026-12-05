$ErrorActionPreference = 'Stop'
if (-not ('SyncTestDispatcher' -as [type])) {
Add-Type -TypeDefinition @'
using System;

public static class SyncTestDispatcher
{
    private static bool s_IsBusy;

    public static string Invoke(Func<string> handler)
    {
        return handler();
    }

    public static bool IsBusy()
    {
        return s_IsBusy;
    }

    public static void SetBusy(bool isBusy)
    {
        s_IsBusy = isBusy;
    }
}
'@
}
$bin = Join-Path (Split-Path $PSScriptRoot) 'bin\Debug\net472'
foreach ($file in @('CommonLib.dll', 'RWCommonLib.dll', 'ReloadersWorkShop.exe')) {
    [Reflection.Assembly]::LoadFrom((Join-Path $bin $file)) | Out-Null
}

$secret = [ReloadersWorkShop.cSyncCrypto]::NewSecret()
$clientNonce = [ReloadersWorkShop.cSyncCrypto]::RandomBytes([ReloadersWorkShop.cSyncCrypto]::NonceLength)
$serverNonce = [ReloadersWorkShop.cSyncCrypto]::RandomBytes([ReloadersWorkShop.cSyncCrypto]::NonceLength)
$client = New-Object ReloadersWorkShop.cSyncCrypto($secret, $clientNonce, $serverNonce, $false)
$server = New-Object ReloadersWorkShop.cSyncCrypto($secret, $clientNonce, $serverNonce, $true)
$plain = [Text.Encoding]::UTF8.GetBytes('companion frame')
$frame = $client.Seal($plain)
$tampered = [byte[]]$frame.Clone()
$tampered[20] = $tampered[20] -bxor 1
try {
    $server.Open($tampered) | Out-Null
    throw 'Tampered frame was accepted'
} catch [Security.Cryptography.CryptographicException] {
}
$opened = $server.Open($frame)
if ([Text.Encoding]::UTF8.GetString($opened) -ne 'companion frame') {
    throw 'Crypto round trip failed'
}
try {
    $server.Open($frame) | Out-Null
    throw 'Replayed frame was accepted'
} catch [Security.Cryptography.CryptographicException] {
}
$response = $server.Seal([Text.Encoding]::UTF8.GetBytes('response'))
if ([Text.Encoding]::UTF8.GetString($client.Open($response)) -ne 'response') {
    throw 'Server-to-client crypto round trip failed'
}

$dir = Join-Path ([IO.Path]::GetTempPath()) ('rws_sync_' + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory $dir | Out-Null
$dbPath = Join-Path $dir 'ReloadersWorkShop.rwd'
try {
    [IO.File]::WriteAllText($dbPath, 'fixture')
    $state = [ReloadersWorkShop.cSyncState]::Load($dbPath)
    $pairingSecret = $state.Pair($dbPath, 'Test phone')
    if (-not $state.VerifyDataFile($dbPath)) {
        throw 'Freshly paired database fingerprint did not verify'
    }

    $data = New-Object ReloadersWorkShop.cDataFiles
    $batch = New-Object ReloadersWorkShop.cBatch
    $batch.BatchID = 1
    $batch.Notes = 'Desktop note'
    $batch.NumRounds = 20
    $batch.DateLoaded = [DateTime]::Today.AddDays(-1)
    $firearm = New-Object ReloadersWorkShop.cFirearm($false)
    $batch.Firearm = $firearm
    $existingTest = New-Object ReloadersWorkShop.cBatchTest
    $existingTest.Batch = $batch
    $existingTest.Firearm = $firearm
    $existingTest.TestDate = [DateTime]::Today.AddDays(-1)
    $existingTest.NumRounds = 1
    $batch.BatchTestList.Add($existingTest)
    $data.BatchList.Add($batch)
    $manufacturer = New-Object ReloadersWorkShop.cManufacturer
    $manufacturer.Name = 'Test maker'
    $caliber = New-Object ReloadersWorkShop.cCaliber($false)
    $caliber.Name = 'Test caliber'
    $ammo = New-Object ReloadersWorkShop.cAmmo($false)
    $ammo.Manufacturer = $manufacturer
    $ammo.PartNumber = 'TEST-1'
    $ammo.Type = 'Factory'
    $ammo.Caliber = $caliber
    $stock = New-Object ReloadersWorkShop.cTransaction
    $stock.Supply = $ammo
    $stock.TransactionType = [ReloadersWorkShop.cTransaction+eTransactionType]::SetStockLevel
    $stock.Quantity = 10
    $ammo.TransactionList.Add($stock)
    $ammo.RecalculateInventory($data)
    $data.AmmoList.Add($ammo)
    $save = [System.Func[bool]] {
        [IO.File]::AppendAllText($dbPath, 's')
        return $true
    }
    $busy = [Delegate]::CreateDelegate([System.Func[bool]], [SyncTestDispatcher].GetMethod('IsBusy'))
    $changed = [System.Action] { }
    $engine = New-Object ReloadersWorkShop.cSyncEngine($data, $state, $dbPath, $save, $busy, $changed)
    $keyBeforeShortNames = [ReloadersWorkShop.cSyncEngine]::AmmoKey($ammo)
    $manufacturer.ShortName = 'TM'
    $ammo.ShortName = 'Compact'
    $shortSnapshot = $engine.BuildSnapshot()
    if ($shortSnapshot['ammo'][0]['shortDescription'] -ne 'TM Compact' -or
        $shortSnapshot['ammo'][0]['description'] -ne $ammo.ToString() -or
        [ReloadersWorkShop.cSyncEngine]::AmmoKey($ammo) -ne $keyBeforeShortNames) {
        throw 'Short names changed ammunition identity or snapshot fallback'
    }
    $syncBullet = New-Object ReloadersWorkShop.cBullet($false)
    $syncBullet.Manufacturer = $manufacturer
    $syncBullet.ShortName = 'Bullet Short'
    $syncPowder = New-Object ReloadersWorkShop.cPowder($false)
    $syncPowder.Manufacturer = $manufacturer
    $syncPowder.Model = 'Powder Full'
    $syncPrimer = New-Object ReloadersWorkShop.cPrimer($false)
    $syncPrimer.Manufacturer = $manufacturer
    $syncPrimer.Model = 'Primer Full'
    $syncCase = New-Object ReloadersWorkShop.cCase($false)
    $syncCase.Manufacturer = $manufacturer
    $syncCase.PartNumber = 'Case Full'
    $syncCase.Caliber = $caliber
    $syncLoad = New-Object ReloadersWorkShop.cLoad($false)
    $syncLoad.Caliber = $caliber
    $syncLoad.Bullet = $syncBullet
    $syncLoad.Powder = $syncPowder
    $syncLoad.Primer = $syncPrimer
    $syncLoad.Case = $syncCase
    $batch.Load = $syncLoad
    $shortBatch = $engine.BuildSnapshot()['batches'][0]
    if ($shortBatch['shortBullet'] -ne 'TM Bullet Short' -or
        $shortBatch['shortPowder'] -ne 'TM Powder Full' -or
        $shortBatch['bullet'] -ne $syncBullet.ToString() -or
        $shortBatch['shortLoad'] -notmatch 'TM Bullet Short') {
        throw 'Batch snapshot did not include full and abbreviated component names'
    }
    $batch.Load = $null

    $invokeOnUi = [Delegate]::CreateDelegate([System.Func[System.Func[string], string]], [SyncTestDispatcher].GetMethod('Invoke'))
    $server = New-Object ReloadersWorkShop.cSyncServer($engine, $state, $invokeOnUi, $busy)
    $server.DataFilePath = $dbPath
    $tcpClient = New-Object Net.Sockets.TcpClient
    try {
        $server.Start(0)
        $tcpClient.Connect([Net.IPAddress]::Loopback, $server.Port)
        $network = $tcpClient.GetStream()
        $clientNonce = [ReloadersWorkShop.cSyncCrypto]::RandomBytes([ReloadersWorkShop.cSyncCrypto]::NonceLength)
        $handshake = New-Object byte[] 20
        [Array]::Copy([Text.Encoding]::ASCII.GetBytes('RWS1'), $handshake, 4)
        [Array]::Copy($clientNonce, 0, $handshake, 4, $clientNonce.Length)
        $network.Write($handshake, 0, $handshake.Length)
        $serverNonce = [ReloadersWorkShop.cSyncCrypto]::ReadExactly($network, [ReloadersWorkShop.cSyncCrypto]::NonceLength)
        $wireCrypto = New-Object ReloadersWorkShop.cSyncCrypto($pairingSecret, $clientNonce, $serverNonce, $false)
        $helloBytes = [ReloadersWorkShop.cSyncCrypto]::ReadFrame($network, [ReloadersWorkShop.cSyncCrypto]::MaxServerFrame)
        $hello = [Text.Encoding]::UTF8.GetString($wireCrypto.Open($helloBytes)) | ConvertFrom-Json
        if ($hello.type -ne 'hello' -or $hello.databaseId -ne $state.DatabaseId -or $hello.epoch -ne $state.Epoch) {
            throw 'Encrypted listener handshake returned the wrong database identity'
        }
        $snapshotRequest = [Text.Encoding]::UTF8.GetBytes('{"cmd":"snapshot"}')
        [ReloadersWorkShop.cSyncCrypto]::WriteFrame($network, $wireCrypto.Seal($snapshotRequest))
        $snapshotBytes = [ReloadersWorkShop.cSyncCrypto]::ReadFrame($network, [ReloadersWorkShop.cSyncCrypto]::MaxServerFrame)
        $snapshotReply = [Text.Encoding]::UTF8.GetString($wireCrypto.Open($snapshotBytes)) | ConvertFrom-Json
        if (-not $snapshotReply.ok -or $snapshotReply.snapshot.databaseId -ne $state.DatabaseId -or
            $snapshotReply.snapshot.ammo.Count -ne 1 -or -not $snapshotReply.snapshot.ammo[0].canRecord) {
            throw 'Encrypted listener did not return a valid snapshot'
        }
        [SyncTestDispatcher]::SetBusy($true)
        [ReloadersWorkShop.cSyncCrypto]::WriteFrame($network, $wireCrypto.Seal([Text.Encoding]::UTF8.GetBytes('{"cmd":"snapshot"}')))
        $busyBytes = [ReloadersWorkShop.cSyncCrypto]::ReadFrame($network, [ReloadersWorkShop.cSyncCrypto]::MaxServerFrame)
        $busyReply = [Text.Encoding]::UTF8.GetString($wireCrypto.Open($busyBytes)) | ConvertFrom-Json
        [SyncTestDispatcher]::SetBusy($false)
        if ($busyReply.ok -or $busyReply.error -ne 'busy') {
            throw 'The listener did not block a snapshot while the desktop was busy'
        }
        [ReloadersWorkShop.cSyncCrypto]::WriteFrame($network, $wireCrypto.Seal([Text.Encoding]::UTF8.GetBytes('{"cmd":"bye"}')))
    }
    finally {
        $server.Stop()
        $tcpClient.Close()
    }

    $operation = [System.Collections.Generic.Dictionary[string, object]]::new()
    $operation['id'] = 'note-op-0001'
    $operation['type'] = 'addBatchNote'
    $operation['batchId'] = 1
    $operation['text'] = 'Phone note'
    $result = $engine.Apply($operation)
    if ($result['status'] -ne 'applied' -or $batch.Notes -notmatch 'Phone note') {
        throw 'Append-note operation did not apply'
    }
    $notesAfterApply = $batch.Notes
    $duplicate = $engine.Apply($operation)
    if ($duplicate['status'] -ne 'duplicate' -or $batch.Notes -ne $notesAfterApply) {
        throw 'Duplicate operation was not idempotent'
    }
    $invalidTimestamp = [System.Collections.Generic.Dictionary[string, object]]::new()
    $invalidTimestamp['id'] = 'note-op-invalid-time'
    $invalidTimestamp['type'] = 'addBatchNote'
    $invalidTimestamp['batchId'] = 1
    $invalidTimestamp['text'] = 'Should not be applied'
    $invalidTimestamp['createdAt'] = 'not-a-date'
    if ($engine.Apply($invalidTimestamp)['status'] -ne 'rejected' -or $batch.Notes -ne $notesAfterApply) {
        throw 'Invalid note timestamp was not rejected without mutation'
    }
    $ammoKey = [ReloadersWorkShop.cSyncEngine]::AmmoKey($ammo)
    $firedOperation = [System.Collections.Generic.Dictionary[string, object]]::new()
    $firedOperation['id'] = 'fired-op-0001'
    $firedOperation['type'] = 'recordFired'
    $firedOperation['ammoKey'] = $ammoKey
    $firedOperation['quantity'] = 3
    $firedOperation['location'] = 'Test range'
    $firedOperation['date'] = [DateTime]::Today.ToString('yyyy-MM-dd')
    $fired = $engine.Apply($firedOperation)
    if ($fired['status'] -ne 'applied' -or $ammo.QuantityOnHand -ne 7 -or
        $ammo.TransactionList[$ammo.TransactionList.Count - 1].TransactionType -ne [ReloadersWorkShop.cTransaction+eTransactionType]::Fired) {
        throw 'Fired-ammunition operation did not create an inventory transaction'
    }
    $firedDuplicate = $engine.Apply($firedOperation)
    if ($firedDuplicate['status'] -ne 'duplicate' -or $ammo.QuantityOnHand -ne 7) {
        throw 'Duplicate fired-ammunition operation changed inventory twice'
    }
    $overdrawOperation = [System.Collections.Generic.Dictionary[string, object]]::new()
    $overdrawOperation['id'] = 'fired-op-overdraw'
    $overdrawOperation['type'] = 'recordFired'
    $overdrawOperation['ammoKey'] = $ammoKey
    $overdrawOperation['quantity'] = 8
    $overdrawOperation['location'] = 'Test range'
    $overdrawOperation['date'] = [DateTime]::Today.ToString('yyyy-MM-dd')
    if ($engine.Apply($overdrawOperation)['status'] -ne 'conflict' -or $ammo.QuantityOnHand -ne 7) {
        throw 'Overdrawn fired-ammunition operation was not rejected as a conflict'
    }
    $ambiguousAmmo = New-Object ReloadersWorkShop.cAmmo($false)
    $ambiguousAmmo.Manufacturer = $manufacturer
    $ambiguousAmmo.PartNumber = $ammo.PartNumber
    $ambiguousAmmo.Type = $ammo.Type
    $ambiguousAmmo.Caliber = $caliber
    $data.AmmoList.Add($ambiguousAmmo)
    $ambiguousOperation = [System.Collections.Generic.Dictionary[string, object]]::new()
    $ambiguousOperation['id'] = 'fired-op-ambiguous'
    $ambiguousOperation['type'] = 'recordFired'
    $ambiguousOperation['ammoKey'] = $ammoKey
    $ambiguousOperation['quantity'] = 1
    $ambiguousOperation['location'] = 'Test range'
    $ambiguousOperation['date'] = [DateTime]::Today.ToString('yyyy-MM-dd')
    if ($engine.Apply($ambiguousOperation)['status'] -ne 'conflict' -or $ammo.QuantityOnHand -ne 7) {
        throw 'Ambiguous ammunition identity was not rejected'
    }
    $newTest = [System.Collections.Generic.Dictionary[string, object]]::new()
    $newTest['testDate'] = [DateTime]::Today.ToString('yyyy-MM-dd')
    $newTest['numRounds'] = 5
    $newTest['notes'] = 'Phone test'
    $shots = [System.Collections.ArrayList]::new()
    $shot = [System.Collections.Generic.Dictionary[string, object]]::new()
    $shot['muzzleVelocity'] = 2800
    $shot['pressure'] = 0
    $shot['misfire'] = $false
    $shot['squib'] = $false
    $shots.Add($shot) | Out-Null
    $newTest['shots'] = $shots
    $testOperation = [System.Collections.Generic.Dictionary[string, object]]::new()
    $testOperation['id'] = 'test-op-0001'
    $testOperation['type'] = 'addBatchTest'
    $testOperation['batchId'] = 1
    $testOperation['test'] = $newTest
    $testResult = $engine.Apply($testOperation)
    if ($testResult['status'] -ne 'applied' -or $batch.BatchTestList.Count -ne 2 -or
        $batch.BatchTestList[0] -ne $existingTest -or $batch.BatchTestList[1].Notes -ne 'Phone test') {
        throw "Batch-test operation did not append while preserving the primary test: status=$($testResult['status']), reason=$($testResult['reason']), count=$($batch.BatchTestList.Count), firstSame=$($batch.BatchTestList[0] -eq $existingTest)"
    }
    $testDuplicate = $engine.Apply($testOperation)
    if ($testDuplicate['status'] -ne 'duplicate' -or $batch.BatchTestList.Count -ne 2) {
        throw 'Duplicate batch-test operation appended a second test'
    }

    $failureState = [ReloadersWorkShop.cSyncState]::Load($dbPath)
    $failureBatch = New-Object ReloadersWorkShop.cBatch
    $failureBatch.BatchID = 2
    $failureBatch.Notes = 'Original'
    $data.BatchList.Add($failureBatch)
    $failureSave = [System.Func[bool]] { return $false }
    $failureEngine = New-Object ReloadersWorkShop.cSyncEngine($data, $failureState, $dbPath, $failureSave, $busy, $changed)
    $failedOperation = [System.Collections.Generic.Dictionary[string, object]]::new()
    $failedOperation['id'] = 'note-op-0002'
    $failedOperation['type'] = 'addBatchNote'
    $failedOperation['batchId'] = 2
    $failedOperation['text'] = 'Must roll back'
    $failed = $failureEngine.Apply($failedOperation)
    if ($failed['status'] -ne 'error' -or $failureBatch.Notes -ne 'Original' -or $failureState.FindReceipt('note-op-0002')) {
        throw 'Failed save did not roll back the mutation'
    }

    [ReloadersWorkShop.cSyncState]::ResetCache()
    $reloadedState = [ReloadersWorkShop.cSyncState]::Load($dbPath)
    if ($reloadedState.FindReceipt('note-op-0001') -ne 'applied' -or $reloadedState.Paused) {
        throw 'Applied operation receipt did not survive reloading the sidecar'
    }
    $reloadedState.BeginOperation($dbPath, 'interrupted-op-0001')
    [ReloadersWorkShop.cSyncState]::ResetCache()
    $pendingState = [ReloadersWorkShop.cSyncState]::Load($dbPath)
    if (-not $pendingState.Paused -or $pendingState.PauseReason -notmatch 'interrupted') {
        throw 'An interrupted operation did not pause after sidecar reload'
    }
    $oldEpoch = $pendingState.Epoch
    $pendingState.Pair($dbPath, 'Test phone') | Out-Null
    if ($pendingState.Paused -or $pendingState.Epoch -ne ($oldEpoch + 1)) {
        throw 'Re-pairing did not clear the pause and advance the epoch'
    }
    [ReloadersWorkShop.cSyncState]::NoteRestored($dbPath)
    if (-not $pendingState.Paused -or $pendingState.PauseReason -notmatch 'backup was restored') {
        throw 'Application restore did not pause sync'
    }
    $pendingState.Pair($dbPath, 'Test phone') | Out-Null
    [IO.File]::AppendAllText($dbPath, 'external edit')
    if ($pendingState.VerifyDataFile($dbPath) -or -not $pendingState.Paused) {
        throw 'External database change did not pause sync'
    }
    Write-Output 'Sync core checks passed.'
}
finally {
    [ReloadersWorkShop.cSyncState]::ResetCache()
    Remove-Item -LiteralPath $dir -Recurse -Force -ErrorAction SilentlyContinue
}
