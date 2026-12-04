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
    }
}
'@
Add-Type -TypeDefinition $source
[ReloadersWorkShop.Companion.AndroidFilterTests]::Run()
Write-Output 'Android filter checks passed.'
