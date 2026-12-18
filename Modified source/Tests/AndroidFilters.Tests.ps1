$ErrorActionPreference = 'Stop'
$modelPath = Join-Path (Split-Path $PSScriptRoot) 'Android Companion\SyncModels.cs'
$source = @'
global using System;
global using System.Collections.Generic;
global using System.Linq;
#nullable enable
'@ + [Environment]::NewLine + (Get-Content -Raw $modelPath) + @'

public static class AndroidFilterTests
{
    public static void Run()
    {
        var batches = new List<BatchSnapshot> {
            new() { Id = 1, Caliber = "9mm" },
            new() { Id = 2, Caliber = "9MM", Archived = true },
            new() { Id = 3, Caliber = ".45" },
            new() { Id = 4, Caliber = "" }
        };
        var ammo = new List<AmmoSnapshot> {
            new() { Key = "one", Caliber = "9mm", OnHand = 10 },
            new() { Key = "zero", Caliber = "9MM", OnHand = 0 },
            new() { Key = "negative", Caliber = "9mm", OnHand = -1 },
            new() { Key = "other", Caliber = ".45", OnHand = 5 }
        };
        if (SnapshotFilters.Batches(batches, false, null).Count != 4 ||
            SnapshotFilters.Ammo(ammo, false, null).Count != 4)
            throw new Exception("Disabling the filters must show every record.");
        var selectedBatches = SnapshotFilters.Batches(batches, true, "9MM");
        if (selectedBatches.Count != 1 || selectedBatches[0].Id != 1)
            throw new Exception("Batch filters must combine caliber and archived state.");
        var selectedAmmo = SnapshotFilters.Ammo(ammo, true, "9MM");
        if (selectedAmmo.Count != 2 || selectedAmmo.Any(item => item.Key == "zero"))
            throw new Exception("Ammo filters must combine caliber and zero quantity.");
        var calibers = SnapshotFilters.Calibers(batches.Select(batch => batch.Caliber));
        if (calibers.Count != 2 || !calibers.Contains(".45") || !calibers.Contains("9mm"))
            throw new Exception("Caliber choices must exclude blanks and ignore case.");
        if (SnapshotFilters.Batches(batches, false, ".45").Single().Id != 3 ||
            SnapshotFilters.Ammo(ammo, false, "missing").Count != 0)
            throw new Exception("Caliber selection returned unexpected records.");
        batches[0].Bullet = "Bullet A";
        batches[0].Case = "Case A";
        batches[0].Powder = "Powder A";
        var records = new List<AmmoSnapshot> {
            new() { Key = "linked", Reload = true, BatchId = 1 },
            new() { Key = "factory", Reload = false, BatchId = 1 },
            new() { Key = "missing", Reload = true, BatchId = 99 },
            new() { Key = "duplicate", Reload = true, BatchId = 2 }
        };
        batches.Add(new BatchSnapshot { Id = 2 });
        var cards = AmmoCard.Create(records, batches);
        if (cards[0].Ammo != records[0] || cards[0].Bullet != "Bullet A" ||
            cards[0].Case != "Case A" || cards[0].Powder != "Powder A")
            throw new Exception("Linked ammunition must display its matching batch components.");
        if (cards.Skip(1).Any(card => card.Bullet != "Unavailable" ||
            card.Case != "Unavailable" || card.Powder != "Unavailable"))
            throw new Exception("Factory, missing and ambiguous batch details must be unavailable.");
        batches[0].Case = "";
        if (AmmoCard.Create(records, batches)[0].Case != "Unavailable")
            throw new Exception("A missing component must be shown as unavailable.");
        batches[0].ShortBullet = "Maker B";
        batches[0].ShortPowder = "Maker P";
        records[0].Description = "Full ammunition description";
        records[0].ShortDescription = "Maker A";
        var shortCard = AmmoCard.Create(records, batches)[0];
        if (shortCard.Bullet != "Maker B" || shortCard.Powder != "Maker P" ||
            shortCard.Ammo.DisplayDescription != "Maker A")
            throw new Exception("Companion cards must prefer available short names.");
        records[0].ShortDescription = "";
        batches[0].ShortBullet = "";
        if (AmmoCard.Create(records, batches)[0].Bullet != "Bullet A" ||
            records[0].DisplayDescription != "Full ammunition description")
            throw new Exception("Older snapshots must fall back to full descriptions.");
        var oldSnapshot = System.Text.Json.JsonSerializer.Deserialize<SyncSnapshot>(
            "{\"batches\":[{\"bullet\":\"Old bullet\",\"powder\":\"Old powder\",\"case\":\"Old case\"}],\"ammo\":[{\"description\":\"Old ammo\"}]}",
            new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web))!;
        if (oldSnapshot.Batches[0].DisplayBullet != "Old bullet" ||
            oldSnapshot.Ammo[0].DisplayDescription != "Old ammo")
            throw new Exception("Legacy JSON snapshots must show their original descriptions.");
        var newSnapshot = System.Text.Json.JsonSerializer.Deserialize<SyncSnapshot>(
            "{\"batches\":[{\"bullet\":\"Full\",\"shortBullet\":\"Short\"}],\"ammo\":[{\"description\":\"Full\",\"shortDescription\":\"Short\"}]}",
            new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web))!;
        if (newSnapshot.Batches[0].DisplayBullet != "Short" || newSnapshot.Ammo[0].DisplayDescription != "Short")
            throw new Exception("New JSON snapshots must show short descriptions.");

        var state = System.Text.Json.JsonSerializer.Deserialize<CompanionState>("{}")!;
        if (state.FiringLocations.Count != 0)
            throw new Exception("Older saved state must start with an empty location history.");
        if (AutomaticSyncPolicy.BlockReason(state, "Home") == null)
            throw new Exception("Automatic sync requires a designated network.");
        state.AutomaticSyncWifi = "Home";
        if (AutomaticSyncPolicy.BlockReason(state, null) == null ||
            AutomaticSyncPolicy.BlockReason(state, "Other") == null ||
            AutomaticSyncPolicy.BlockReason(state, "home") == null ||
            AutomaticSyncPolicy.BlockReason(state, "Home") != null)
            throw new Exception("Automatic sync must require the exact verified Wi-Fi name.");
        state.AutomaticSyncBlocked = true;
        var pausedState = System.Text.Json.JsonSerializer.Deserialize<CompanionState>(
            System.Text.Json.JsonSerializer.Serialize(state))!;
        if (!pausedState.AutomaticSyncBlocked || pausedState.AutomaticSyncWifi != "Home" ||
            AutomaticSyncPolicy.BlockReason(pausedState, "Home") == null)
            throw new Exception("A failed sync must stay paused after restoring saved state.");
        pausedState.AutomaticSyncBlocked = false;
        if (AutomaticSyncPolicy.BlockReason(pausedState, "Home") != null)
            throw new Exception("A successful manual retry should re-enable automatic sync on the designated network.");
        state.RememberFiringLocation("Range A");
        state.RememberFiringLocation("Range B");
        state.RememberFiringLocation("range a");
        var persistedState = System.Text.Json.JsonSerializer.Deserialize<CompanionState>(
            System.Text.Json.JsonSerializer.Serialize(state))!;
        if (persistedState.FiringLocations.Count != 2 || persistedState.FiringLocations[0] != "range a" ||
            persistedState.FiringLocations[1] != "Range B")
            throw new Exception("Location history must persist in most-recent order without duplicates.");
        var firedAmmo = new AmmoSnapshot { Key = "ammo key", OnHand = 10 };
        var payload = FiredAmmoEntry.CreatePayload(firedAmmo, "3", " Range A ", new DateTime(2026, 12, 3));
        if (payload["ammoKey"]!.GetValue<string>() != "ammo key" ||
            payload["quantity"]!.GetValue<int>() != 3 ||
            payload["location"]!.GetValue<string>() != "Range A" ||
            payload["date"]!.GetValue<string>() != "2026-12-03")
            throw new Exception("Fired-ammo payload must preserve the entered quantity, location and date.");
        foreach (var invalid in new[] { "", "0", "11", "1.5", "1000001" })
        {
            try
            {
                FiredAmmoEntry.CreatePayload(firedAmmo, invalid, "Range A", DateTime.Today);
                throw new Exception("Invalid fired quantity was accepted: " + invalid);
            }
            catch (FormatException) { }
        }
        foreach (var invalid in new[] { "", "   ", new string('x', 101) })
        {
            try
            {
                FiredAmmoEntry.CreatePayload(firedAmmo, "1", invalid, DateTime.Today);
                throw new Exception("Invalid location was accepted.");
            }
            catch (FormatException) { }
        }

        var inventoryState = new CompanionState
        {
            Snapshot = new SyncSnapshot
            {
                Ammo = new List<AmmoSnapshot> { new() { Key = "linked|ammo", BatchId = 7, OnHand = 10 } }
            }
        };
        var firedOperation = new PendingOperation
        {
            Type = "recordFired",
            BatchId = 7,
            Payload = new JsonObject
            {
                ["ammoKey"] = "linked|ammo",
                ["quantity"] = 3,
                ["location"] = "Range A",
                ["date"] = "2026-12-03"
            }
        };
        inventoryState.Pending.Add(firedOperation);
        if (!inventoryState.ApplyLocalInventoryDeduction(firedOperation) ||
            inventoryState.Snapshot.Ammo[0].OnHand != 7 || firedOperation.LocalOnHandDeduction != 3)
            throw new Exception("Queueing fired ammunition must reduce local on-hand quantity.");
        var editableAmmo = inventoryState.Snapshot.Ammo[0].WithOnHand(
            inventoryState.Snapshot.Ammo[0].OnHand + firedOperation.LocalOnHandDeduction);
        if (editableAmmo.OnHand != 10)
            throw new Exception("Editing a queued fired change must allow its previous deduction back.");
        inventoryState.ReleaseLocalInventoryDeduction(firedOperation);
        if (inventoryState.Snapshot.Ammo[0].OnHand != 10 || firedOperation.LocalOnHandDeduction != 0)
            throw new Exception("Releasing a local deduction must restore the on-hand quantity.");
        if (firedOperation.BatchDisplay(inventoryState) != "Batch #7")
            throw new Exception("Queued fired changes must show their batch number.");
        var unlinkedOperation = new PendingOperation
        {
            Type = "recordFired",
            Payload = new JsonObject
            {
                ["ammoKey"] = "factory",
                ["quantity"] = 2
            }
        };
        var freshSnapshot = new SyncSnapshot
        {
            Ammo = new List<AmmoSnapshot>
            {
                new() { Key = "linked|ammo", BatchId = 7, OnHand = 8 },
                new() { Key = "factory", BatchId = 0, OnHand = 4 }
            }
        };
        var conflictOperation = new PendingOperation
        {
            Type = "recordFired",
            Status = "conflict",
            Payload = new JsonObject
            {
                ["ammoKey"] = "factory",
                ["quantity"] = 2
            }
        };
        inventoryState.Pending = new List<PendingOperation>
        {
            new()
            {
                Type = "recordFired",
                Payload = new JsonObject { ["ammoKey"] = "linked|ammo", ["quantity"] = 3 }
            },
            conflictOperation
        };
        inventoryState.SetSnapshot(freshSnapshot);
        if (inventoryState.Snapshot.Ammo[0].OnHand != 5 ||
            inventoryState.Snapshot.Ammo[1].OnHand != 4 ||
            inventoryState.Pending[0].LocalOnHandDeduction != 3 ||
            conflictOperation.LocalOnHandDeduction != 0)
            throw new Exception("A refreshed snapshot must reapply only still-queued local deductions.");
        if (inventoryState.Pending[0].BatchDisplay(inventoryState) != "Batch #7")
            throw new Exception("Queued fired changes must resolve batch numbers from the snapshot.");
        if (unlinkedOperation.BatchDisplay(inventoryState) != "Batch #0 (unlinked)")
            throw new Exception("Unlinked queued changes must state that no batch is linked.");
        var pendingNote = new PendingOperation
        {
            Type = "addBatchNote",
            BatchId = 12,
            Payload = new JsonObject { ["batchId"] = 12, ["text"] = "Note" }
        };
        if (pendingNote.BatchDisplay(inventoryState) != "Batch #12")
            throw new Exception("Queued batch changes must show their batch number.");
        var persistedOperation = System.Text.Json.JsonSerializer.Deserialize<PendingOperation>(
            System.Text.Json.JsonSerializer.Serialize(firedOperation))!;
        if (persistedOperation.LocalOnHandDeduction != 0 || persistedOperation.Quantity != 3 ||
            persistedOperation.AmmoKey != "linked|ammo")
            throw new Exception("Pending-operation inventory metadata must round-trip through saved state.");
    }
}
'@
Add-Type -TypeDefinition $source
[ReloadersWorkShop.Companion.AndroidFilterTests]::Run()
Write-Output 'Android filter checks passed.'
