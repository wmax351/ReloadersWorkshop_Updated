$ErrorActionPreference = 'Stop'
$bin = Join-Path (Split-Path $PSScriptRoot) 'bin\Debug\net472'
foreach ($file in @('CommonLib.dll', 'RWCommonLib.dll', 'ReloadersWorkShop.exe')) {
    [Reflection.Assembly]::LoadFrom((Join-Path $bin $file)) | Out-Null
}

$data = New-Object ReloadersWorkShop.cDataFiles
$doc = New-Object ReloadersWorkShop.cRWXMLDocument($data)
$manufacturer = New-Object ReloadersWorkShop.cManufacturer
$manufacturer.Name = 'Example'
$powder = New-Object ReloadersWorkShop.cPowder($false)
$powder.Manufacturer = $manufacturer
$powder.Type = 'Example'

$namesData = New-Object ReloadersWorkShop.cDataFiles
$namesManufacturer = New-Object ReloadersWorkShop.cManufacturer
$namesManufacturer.Name = 'Full Manufacturer'
$namesManufacturer.ShortName = 'FM'
$namesManufacturer.Powder = $true
$namesData.ManufacturerList.Add($namesManufacturer)
$namesPowder = New-Object ReloadersWorkShop.cPowder($false)
$namesPowder.Manufacturer = $namesManufacturer
$namesPowder.Model = 'Full Model'
$namesPowder.ShortName = 'Short Model'
$namesDoc = New-Object ReloadersWorkShop.cRWXMLDocument($namesData)
$namesRoot = $namesDoc.CreateElement('Root')
$namesManufacturer.Export($namesDoc, $namesRoot)
$namesPowder.Export($namesDoc, $namesRoot, $false, $false)
$manufacturerCopy = New-Object ReloadersWorkShop.cManufacturer
if (-not $manufacturerCopy.Import($namesDoc, $namesRoot.SelectSingleNode('Manufacturer')) -or $manufacturerCopy.ShortName -ne 'FM') {
    throw 'Manufacturer short name was not preserved in XML'
}
$powderCopy = New-Object ReloadersWorkShop.cPowder($false)
if (-not $powderCopy.Import($namesDoc, $namesRoot.SelectSingleNode('Powder'), $namesData) -or $powderCopy.ShortName -ne 'Short Model') {
    throw 'Supply short name was not preserved in XML'
}
$identityRoot = $namesDoc.CreateElement('Root')
$namesPowder.Export($namesDoc, $identityRoot, $true, $false)
if ($identityRoot.SelectSingleNode('PowderIdentity/ShortName') -ne $null) {
    throw 'Supply short name was incorrectly added to an identity'
}
if ($namesPowder.DisplayShortName($namesPowder.ToString()) -ne 'FM Short Model' -or
    (New-Object ReloadersWorkShop.cPowder($namesPowder)).ShortName -ne 'Short Model' -or
    (New-Object ReloadersWorkShop.cManufacturer($namesManufacturer)).ShortName -ne 'FM') {
    throw 'Short display names or copy operations failed'
}
$namesPowder.ShortName = ''
if ($namesPowder.DisplayShortName($namesPowder.ToString()) -ne 'FM Full Model') {
    throw 'Manufacturer abbreviation must preserve the full component description'
}
$namesManufacturer.ShortName = ''
if ($namesPowder.DisplayShortName($namesPowder.ToString()) -ne $namesPowder.ToString()) {
    throw 'Missing abbreviations must preserve the full description'
}
$incomingManufacturer = New-Object ReloadersWorkShop.cManufacturer
$incomingManufacturer.Name = $namesManufacturer.Name
$incomingManufacturer.ShortName = 'FM'
if ($namesManufacturer.Append($incomingManufacturer, $true) -ne 1 -or $namesManufacturer.ShortName -ne '') {
    throw 'Manufacturer merge preflight changed the short name'
}
$namesManufacturer.Append($incomingManufacturer, $false) | Out-Null
$namesPowder.Append($powderCopy, $false) | Out-Null
if ($namesManufacturer.ShortName -ne 'FM' -or $namesPowder.ShortName -ne 'Short Model') {
    throw 'Merge did not preserve incoming short names'
}
$formatter = New-Object System.Runtime.Serialization.Formatters.Binary.BinaryFormatter
$stream = New-Object System.IO.MemoryStream
try {
    $formatter.Serialize($stream, $namesPowder)
    $stream.Position = 0
    $roundTrip = $formatter.Deserialize($stream)
    if ($roundTrip.ShortName -ne 'Short Model' -or $roundTrip.Manufacturer.ShortName -ne 'FM') {
        throw 'Binary serialization lost short names'
    }
} finally { $stream.Dispose() }
$oldManufacturer = $namesDoc.CreateElement('Manufacturer')
$oldManufacturer.InnerXml = '<Name>Old Manufacturer</Name>'
$oldCopy = New-Object ReloadersWorkShop.cManufacturer
$oldCopy.Import($namesDoc, $oldManufacturer) | Out-Null
if ($oldCopy.ShortName -ne '') { throw 'Legacy XML without short names did not retain the default' }
$emptyRoot = $namesDoc.CreateElement('Root')
$oldCopy.Export($namesDoc, $emptyRoot)
$emptyCopy = New-Object ReloadersWorkShop.cManufacturer
$emptyCopy.Import($namesDoc, $emptyRoot.SelectSingleNode('Manufacturer')) | Out-Null
if ($emptyCopy.ShortName -ne '') { throw 'Empty short name did not survive XML export and import' }
$preference = New-Object ReloadersWorkShop.Preferences.cPreferences
$preference.UseShortNames = $true
$stream = New-Object System.IO.MemoryStream
try {
    $formatter.Serialize($stream, $preference)
    $stream.Position = 0
    if (-not $formatter.Deserialize($stream).UseShortNames) {
        throw 'Binary serialization lost the short-name display preference'
    }
} finally { $stream.Dispose() }
$namesData.PowderList.Add($namesPowder)
$form = New-Object ReloadersWorkShop.cShortNamesForm($namesData)
try {
    $flags = [Reflection.BindingFlags]'Instance,NonPublic'
    $grid = $form.GetType().GetField('m_Grid', $flags).GetValue($form)
    $toggle = $form.GetType().GetField('m_UseShortNames', $flags).GetValue($form)
    $manufacturerRow = @($grid.Rows | Where-Object { $_.Tag -eq $namesManufacturer })[0]
    $powderRow = @($grid.Rows | Where-Object { $_.Tag -eq $namesPowder })[0]
    $manufacturerRow.Cells['ShortName'].Value = 'Edit Maker'
    $powderRow.Cells['ShortName'].Value = 'Edit Powder'
    $toggle.Checked = $true
    if ($namesManufacturer.ShortName -ne 'FM' -or $namesPowder.ShortName -ne 'Short Model') {
        throw 'Editing the short-name dialog mutated data before save'
    }
    $form.GetType().GetMethod('OnSave', $flags).Invoke($form, @($form, [EventArgs]::Empty)) | Out-Null
    if ($namesManufacturer.ShortName -ne 'Edit Maker' -or $namesPowder.ShortName -ne 'Edit Powder' -or
        -not $namesData.Preferences.UseShortNames) {
        throw 'Short-name dialog did not save its edited values and display preference'
    }
} finally { $form.Dispose() }
$batchMaker = New-Object ReloadersWorkShop.cManufacturer
$batchMaker.Name = 'Batch Editor'
$batchMaker.ShortName = 'BE'
$batchAmmo = New-Object ReloadersWorkShop.cAmmo($false)
$batchAmmo.Manufacturer = $batchMaker
$batchAmmo.PartNumber = 'Batch 123'
$batchAmmo.ShortName = 'Practice'
$item = New-Object System.Windows.Forms.ListViewItem('BE')
$item.SubItems.Add('Practice') | Out-Null
$item.Tag = $batchAmmo
$staticFlags = [Reflection.BindingFlags]'Static,NonPublic'
$itemArgs = [object[]]::new(1)
$itemArgs[0] = $item.PSObject.BaseObject
if (-not [ReloadersWorkShop.cListView].GetMethod('IsBatchEditorItem', $staticFlags).Invoke($null, $itemArgs) -or
    [ReloadersWorkShop.cListView].GetMethod('BatchEditorPartNumber', $staticFlags).Invoke($null, $itemArgs) -ne 'Batch 123') {
    throw 'Batch links must use ammunition identity rather than short display text'
}

$types = @{
    'Purchase' = 'Purchase'
    'Add Purchase' = 'Purchase'
    'SetStockLevel' = 'SetStockLevel'
    'Initial Stock' = 'SetStockLevel'
    'Add Initial Stock' = 'SetStockLevel'
    'AddStock' = 'AddStock'
    'Increase Stock' = 'AddStock'
    'ReduceStock' = 'ReduceStock'
    'Reduce Stock' = 'ReduceStock'
    'Fired' = 'Fired'
    'Fired Ammo' = 'Fired'
    'Record Fired Ammo' = 'Fired'
}
foreach ($name in $types.Keys) {
    $node = $doc.CreateElement('Transaction')
    $node.InnerXml = "<TransactionType>$name</TransactionType><Quantity>1</Quantity>"
    $transaction = New-Object ReloadersWorkShop.cTransaction
    $transaction.Import($doc, $node, $data) | Out-Null
    if ($transaction.TransactionType.ToString() -ne $types[$name]) {
        throw "Incorrect transaction type: $name"
    }
}
$unknownTransaction = $doc.CreateElement('Transaction')
$unknownTransaction.InnerXml = '<TransactionType>Unexpected</TransactionType>'
try {
    $transaction = New-Object ReloadersWorkShop.cTransaction
    $transaction.Import($doc, $unknownTransaction, $data) | Out-Null
    throw 'Unknown transaction type was accepted'
} catch [ArgumentException] {
}

$sections = [ReloadersWorkShop.cXMLImportSections]::Transactions
foreach ($value in @($true, $false)) {
    $legacyDoc = New-Object ReloadersWorkShop.cRWXMLDocument($data)
    $legacyDoc.LoadXml("<Body>Reloader's WorkShop test<Transaction><TransactionType>Purchase</TransactionType></Transaction></Body>")
    $answer = [System.Func[System.Nullable[bool]]] { return $value }
    if (-not $legacyDoc.Import($true, $false, $sections, $answer)) {
        throw "Legacy ApplyTax preflight failed: $value"
    }
    $tax = $legacyDoc.SelectSingleNode('/Body/Transaction/ApplyTax')
    $expected = if ($value) { 'Yes' } else { 'No' }
    if ($tax.InnerText -ne $expected) {
        throw "Incorrect legacy ApplyTax choice: $value"
    }
}
$cancelledDoc = New-Object ReloadersWorkShop.cRWXMLDocument($data)
$cancelledDoc.LoadXml("<Body>Reloader's WorkShop test<Transaction><TransactionType>Purchase</TransactionType></Transaction></Body>")
$promptCount = 0
$cancel = [System.Func[System.Nullable[bool]]] { $script:promptCount++; return $null }
$toolCountBeforeCancel = $data.ToolList.Count
try {
    $cancelledDoc.Import($true, $false, $sections, $cancel) | Out-Null
    throw 'Legacy ApplyTax cancellation was ignored'
} catch [OperationCanceledException] {
}
if ($promptCount -ne 1 -or $cancelledDoc.SelectSingleNode('/Body/Transaction/ApplyTax') -ne $null -or $data.ToolList.Count -ne $toolCountBeforeCancel) {
    throw 'Cancelled legacy ApplyTax preflight mutated the XML or skipped the prompt'
}
$invalidImport = New-Object ReloadersWorkShop.cRWXMLDocument($data)
$invalidImport.LoadXml("<Body>Reloader's WorkShop test<Transaction><TransactionType>Unexpected</TransactionType></Transaction></Body>")
try {
    $invalidImport.Import($true, $false, $sections, $null) | Out-Null
    throw 'Unknown transaction type passed import preflight'
} catch [System.IO.InvalidDataException] {
}

$emptyImport = New-Object ReloadersWorkShop.cRWXMLDocument($data)
$emptyImport.LoadXml("<Body>Reloader's WorkShop test</Body>")
if (-not $emptyImport.Import($true, $false, [ReloadersWorkShop.cXMLImportSections]::All, $null)) {
    throw 'An XML file with no collections was rejected'
}

foreach ($value in @($true, $false)) {
    $transaction = New-Object ReloadersWorkShop.cTransaction
    $transaction.Supply = $powder
    $transaction.Quantity = 1
    $transaction.ApplyTax = $value
    $parent = $doc.CreateElement('Root')
    $transaction.Export($doc, $parent)
    $node = $parent.SelectSingleNode('Transaction')
    $expected = if ($value) { 'Yes' } else { 'No' }
    if ($node.SelectSingleNode('ApplyTax').InnerText -ne $expected) {
        throw "Incorrect ApplyTax export: $value"
    }
    $copy = New-Object ReloadersWorkShop.cTransaction
    $copy.Import($doc, $node, $data) | Out-Null
    if ($copy.ApplyTax -ne $value) {
        throw "Incorrect ApplyTax import: $value"
    }
}

foreach ($tag in @('ChargeTests', 'ChargeTestList')) {
    $node = $doc.CreateElement('Charge')
    $node.InnerXml = "<PowderWeight>4</PowderWeight><$tag><ChargeTest><MuzzleVelocity>1200</MuzzleVelocity></ChargeTest></$tag>"
    $charge = New-Object ReloadersWorkShop.cCharge
    if (-not $charge.Import($doc, $node, $data) -or $charge.TestList.Count -ne 1 -or $charge.TestList[0].MuzzleVelocity -ne 1200) {
        throw "Incorrect charge-test import: $tag"
    }
}
$charge = New-Object ReloadersWorkShop.cCharge
$charge.PowderWeight = 4
$chargeTest = New-Object ReloadersWorkShop.cChargeTest
$chargeTest.MuzzleVelocity = 1200
$charge.AddTest($chargeTest)
$chargeParent = $doc.CreateElement('Root')
$charge.Export($doc, $chargeParent)
if ($chargeParent.SelectSingleNode('Charge/ChargeTests/ChargeTest') -eq $null) {
    throw 'Charge export did not use the canonical ChargeTests tag'
}

$caliber = New-Object ReloadersWorkShop.cCaliber($false)
$caliber.Name = 'Example'
$bullet = New-Object ReloadersWorkShop.cBullet($false)
$bullet.Manufacturer = $manufacturer
$primer = New-Object ReloadersWorkShop.cPrimer($false)
$primer.Manufacturer = $manufacturer
$case = New-Object ReloadersWorkShop.cCase($false)
$case.Manufacturer = $manufacturer
$case.Caliber = $caliber
$load = New-Object ReloadersWorkShop.cLoad($false)
$load.Caliber = $caliber
$load.Bullet = $bullet
$load.Powder = $powder
$load.Primer = $primer
$load.Case = $case
$batch = New-Object ReloadersWorkShop.cBatch
$batch.Load = $load
$batch.CBTO = 1.234
$parent = $doc.CreateElement('Root')
$batch.Export($doc, $parent)
if ([double]::Parse($parent.SelectSingleNode('Batch/CBTO').InnerText) -ne $batch.CBTO) {
    throw 'Incorrect batch CBTO export'
}
$batchCopy = New-Object ReloadersWorkShop.cBatch
if (-not $batchCopy.Import($doc, $parent.SelectSingleNode('Batch'), $data) -or $batchCopy.CBTO -ne $batch.CBTO) {
    throw 'Incorrect batch CBTO round trip'
}

$testA = New-Object ReloadersWorkShop.cBatchTest
$testA.NumRounds = 1
$testB = New-Object ReloadersWorkShop.cBatchTest
$testB.NumRounds = 2
$testC = New-Object ReloadersWorkShop.cBatchTest
$testC.NumRounds = 3
$batch.BatchTestList.Add($testA)
$batch.BatchTestList.Add($testB)
$batch.BatchTestList.Add($testC)
$batch.SetPrimaryTest(2)
if ($batch.BatchTest.NumRounds -ne 3 -or $batch.BatchTestList.Count -ne 3 -or $batch.BatchTestList[1].NumRounds -ne 1) {
    throw 'Incorrect primary batch test selection'
}
$batch.BatchTest = $testA
if ($batch.BatchTestList.Count -ne 3 -or $batch.BatchTest.NumRounds -ne 1) {
    throw 'Setting the primary batch test must preserve other tests'
}
$batch.BatchTest = $null
if ($batch.BatchTestList.Count -ne 2 -or $batch.BatchTest.NumRounds -ne 1) {
    throw 'Removing the primary batch test must promote the next test'
}
$batch.BatchTestList.Clear()

$mergeA = New-Object ReloadersWorkShop.cBatchTest
$mergeA.Temperature = 50
$mergeA.NumRounds = 2
$mergeA.Notes = 'First'
foreach ($v in 2800, 2810) { $s = New-Object ReloadersWorkShop.cTestShot; $s.MuzzleVelocity = $v; $mergeA.TestShotList.Add($s) }
$mergeB = New-Object ReloadersWorkShop.cBatchTest
$mergeB.Temperature = 80
$mergeB.NumRounds = 1
$mergeB.Notes = 'Second'
$s = New-Object ReloadersWorkShop.cTestShot; $s.MuzzleVelocity = 2900; $mergeB.TestShotList.Add($s)
$sources = [System.Collections.Generic.List[ReloadersWorkShop.cBatchTest]]::new()
$sources.Add($mergeA); $sources.Add($mergeB)
$conflicts = [ReloadersWorkShop.cBatchTestMerger]::FindConflicts($sources)
if ($conflicts.Count -ne 1 -or $conflicts[0].Name -ne 'Temperature') { throw 'Merge conflict detection failed' }
$choices = [System.Collections.Generic.Dictionary[string,int]]::new()
$choices['Temperature'] = 1
$picked = [System.Collections.Generic.List[ReloadersWorkShop.cTestShot]]::new()
$picked.Add($mergeA.TestShotList[1]); $picked.Add($mergeB.TestShotList[0])
$merged = [ReloadersWorkShop.cBatchTestMerger]::Merge($sources, $picked, $conflicts, $choices)
if ($merged.Temperature -ne 80 -or $merged.TestShotList.Count -ne 2 -or $merged.MuzzleVelocity -ne 2855 -or $merged.NumRounds -ne 3 -or $merged.Notes -notmatch 'First' -or $merged.Notes -notmatch 'Second') {
    throw 'Merged batch test is incorrect'
}
if ($mergeA.TestShotList.Count -ne 2 -or $mergeA.Temperature -ne 50 -or $mergeA.Notes -ne 'First') { throw 'Merge modified an original test' }

foreach ($kind in @('Gear', 'Tool')) {
    if ($kind -eq 'Gear') {
        $obj = New-Object ReloadersWorkShop.cGear ([ReloadersWorkShop.cGear+eGearTypes]::Misc)
        $copy = New-Object ReloadersWorkShop.cGear ([ReloadersWorkShop.cGear+eGearTypes]::Misc)
    } else {
        $obj = New-Object ReloadersWorkShop.cTool ([ReloadersWorkShop.cTool+eToolTypes]::Other)
        $copy = New-Object ReloadersWorkShop.cTool ([ReloadersWorkShop.cTool+eToolTypes]::Other)
    }
    $obj.Manufacturer = $manufacturer
    $obj.PartNumber = 'TEST'
    $obj.Description = 'Example'
    $obj.Tax = 2.5
    $obj.Shipping = 7.25
    $copy.Manufacturer = $manufacturer
    $element = $doc.CreateElement($kind)
    $obj.Export($doc, $element, $false)
    if ([double]::Parse($element.SelectSingleNode('Shipping').InnerText) -ne $obj.Shipping) {
        throw "Incorrect $kind shipping export"
    }
    $element.RemoveChild($element.SelectSingleNode('Manufacturer')) | Out-Null
    if (-not $copy.Import($doc, $element, $data) -or $copy.Tax -ne $obj.Tax -or $copy.Shipping -ne $obj.Shipping) {
        throw "Incorrect $kind tax/shipping import"
    }
}

$sourceData = New-Object ReloadersWorkShop.cDataFiles
$sourceData.ToolList.Add($obj) | Out-Null
$secondTool = New-Object ReloadersWorkShop.cTool ([ReloadersWorkShop.cTool+eToolTypes]::Press)
$secondTool.Manufacturer = $manufacturer
$secondTool.PartNumber = 'TEST-2'
$secondTool.Description = 'Second example'
$sourceData.ToolList.Add($secondTool) | Out-Null
$toolExport = New-Object ReloadersWorkShop.cRWXMLDocument($sourceData)
$toolRoot = $toolExport.CreateElement('Body')
$sourceData.ToolList.Export($toolExport, $toolRoot)
if (@($toolRoot.SelectNodes('ToolList/Tool')).Count -ne 2) {
    throw 'Tool export did not create distinct Tool wrappers'
}
$toolData = New-Object ReloadersWorkShop.cDataFiles
$toolImport = New-Object ReloadersWorkShop.cRWXMLDocument($toolData)
$toolImport.LoadXml("<Body>Reloader's WorkShop test$($toolRoot.InnerXml)$($toolRoot.InnerXml)</Body>")
if (-not $toolImport.Import($true, $false, [ReloadersWorkShop.cXMLImportSections]::Tools, $null) -or $toolData.ToolList.Count -ne 2) {
    throw 'Tool-only import did not restore distinct tools once across duplicate collections'
}
if ($toolData.ToolList[0].ToolType -ne [ReloadersWorkShop.cTool+eToolTypes]::Other -or
    $toolData.ToolList[1].ToolType -ne [ReloadersWorkShop.cTool+eToolTypes]::Press -or
    $toolData.ToolList[0].Manufacturer.Name -ne 'Example') {
    throw 'Tool import did not restore ToolType values or an unresolved manufacturer name'
}

$scope = New-Object ReloadersWorkShop.cScope
$scope.Manufacturer = $manufacturer
$scope.PartNumber = 'SCOPE-1'
$scope.Power = '4'
$scope.Objective = '32'
$redDot = New-Object ReloadersWorkShop.cRedDot
$redDot.Manufacturer = $manufacturer
$redDot.PartNumber = 'DOT-1'
$redDot.DotMOA = 2
$light = New-Object ReloadersWorkShop.cLight
$light.Manufacturer = $manufacturer
$light.PartNumber = 'LIGHT-1'
$light.Lumens = 500
$light.Battery = 'CR123'
$magnifier = New-Object ReloadersWorkShop.cMagnifier
$magnifier.Manufacturer = $manufacturer
$magnifier.PartNumber = 'MAG-1'
$magnifier.Magnification = '3'
$magnifier.EyeRelief = 2.5
$magnifier.FoV = 35
$gearData = New-Object ReloadersWorkShop.cDataFiles
$gearData.GearList.Add($scope) | Out-Null
$gearData.GearList.Add($redDot) | Out-Null
$gearData.GearList.Add($light) | Out-Null
$gearData.GearList.Add($magnifier) | Out-Null
$gearExport = New-Object ReloadersWorkShop.cRWXMLDocument($gearData)
$gearRoot = $gearExport.CreateElement('Body')
$gearData.GearList.Export($gearExport, $gearRoot)
if (@($gearRoot.SelectNodes('GearList/Gear')).Count -ne 4) {
    throw 'Gear export did not create Gear wrappers'
}
$gearCopyData = New-Object ReloadersWorkShop.cDataFiles
$gearImport = New-Object ReloadersWorkShop.cRWXMLDocument($gearCopyData)
$gearImport.LoadXml("<Body>Reloader's WorkShop test$($gearRoot.InnerXml)</Body>")
if (-not $gearImport.Import($true, $false, [ReloadersWorkShop.cXMLImportSections]::Gear, $null) -or $gearCopyData.GearList.Count -ne 4) {
    throw 'Gear import did not restore multiple gear records'
}
if ($gearCopyData.GearList[0] -isnot [ReloadersWorkShop.cScope] -or
    $gearCopyData.GearList[0].Power -ne '4' -or
    $gearCopyData.GearList[1] -isnot [ReloadersWorkShop.cRedDot] -or
    $gearCopyData.GearList[1].DotMOA -ne 2 -or
    $gearCopyData.GearList[2] -isnot [ReloadersWorkShop.cLight] -or
    $gearCopyData.GearList[2].Lumens -ne 500 -or
    $gearCopyData.GearList[3] -isnot [ReloadersWorkShop.cMagnifier] -or
    $gearCopyData.GearList[3].FoV -ne 35) {
    throw 'Gear import did not restore subtype data'
}

$nestedData = New-Object ReloadersWorkShop.cDataFiles
$nestedData.ManufacturerList.AddManufacturer($manufacturer) | Out-Null
$nestedCaliber = New-Object ReloadersWorkShop.cCaliber($false)
$nestedCaliber.FirearmType = [ReloadersWorkShop.cFirearm+eFireArmType]::Rifle
$nestedCaliber.Name = 'Nested Caliber'
$nestedData.CaliberList.AddCaliber($nestedCaliber) | Out-Null
$existingAmmo = New-Object ReloadersWorkShop.cAmmo($false)
$existingAmmo.Manufacturer = $manufacturer
$existingAmmo.PartNumber = 'NESTED-1'
$existingAmmo.Type = 'Factory'
$existingAmmo.Caliber = $nestedCaliber
$existingAmmo.FirearmType = [ReloadersWorkShop.cFirearm+eFireArmType]::Rifle
$nestedData.AmmoList.AddSupply($existingAmmo) | Out-Null
$nestedDoc = New-Object ReloadersWorkShop.cRWXMLDocument($nestedData)
$nestedDoc.LoadXml("<Body>Reloader's WorkShop test<AmmoList><Ammo><SupplyType>Ammo</SupplyType><FirearmType>Rifle</FirearmType><Manufacturer>Example</Manufacturer><PartNumber>NESTED-1</PartNumber><Type>Factory</Type><CaliberIdentity><FirearmType>Rifle</FirearmType><Name>Nested Caliber</Name></CaliberIdentity><AmmoTestList><AmmoTest><NumRounds>10</NumRounds></AmmoTest></AmmoTestList></Ammo></AmmoList></Body>")
$nestedImportResult = $nestedDoc.Import($true, $false, [ReloadersWorkShop.cXMLImportSections]::AmmoTests, $null)
if (-not $nestedImportResult -or $nestedData.AmmoList[0].TestList.Count -ne 1) {
    throw 'Nested-only ammo-test selection did not update its matching ammo record'
}

$transactionData = New-Object ReloadersWorkShop.cDataFiles
$transactionData.ManufacturerList.AddManufacturer($manufacturer) | Out-Null
$existingPowder = New-Object ReloadersWorkShop.cPowder($false)
$existingPowder.Manufacturer = $manufacturer
$existingPowder.Type = 'Example'
$existingPowder.FirearmType = [ReloadersWorkShop.cFirearm+eFireArmType]::Rifle
$transactionData.PowderList.AddPowder($existingPowder) | Out-Null
$transactionDoc = New-Object ReloadersWorkShop.cRWXMLDocument($transactionData)
$transactionDoc.LoadXml("<Body>Reloader's WorkShop test<PowderList><Powder><SupplyType>Powder</SupplyType><FirearmType>Rifle</FirearmType><Manufacturer>Example</Manufacturer><Type>Example</Type><TransactionList><Transaction><TransactionType>Purchase</TransactionType><Quantity>1</Quantity><ApplyTax>No</ApplyTax></Transaction></TransactionList></Powder></PowderList></Body>")
if (-not $transactionDoc.Import($true, $false, [ReloadersWorkShop.cXMLImportSections]::Transactions, $null) -or
    $transactionData.PowderList[0].TransactionList.Count -ne 1 -or
    $transactionData.PowderList[0].TransactionList[0].ApplyTax) {
    throw 'Transactions-only selection did not update a matching supply'
}

$countOnlyData = New-Object ReloadersWorkShop.cDataFiles
$countOnlyDoc = New-Object ReloadersWorkShop.cRWXMLDocument($countOnlyData)
$countOnlyDoc.LoadXml("<Body>Reloader's WorkShop test<ToolList><Tool><ToolType>Press</ToolType><Manufacturer>Example</Manufacturer><PartNumber>COUNT-ONLY</PartNumber><Description>Preview</Description></Tool></ToolList><Transaction><TransactionType>Purchase</TransactionType></Transaction></Body>")
$countOnlyPromptCount = 0
$countOnlyPrompt = [System.Func[System.Nullable[bool]]] { $script:countOnlyPromptCount++; return $null }
$previewSections = [ReloadersWorkShop.cXMLImportSections]::Tools -bor [ReloadersWorkShop.cXMLImportSections]::Transactions
if (-not $countOnlyDoc.Import($true, $true, $previewSections, $countOnlyPrompt) -or
    $countOnlyData.ToolList.Count -ne 0 -or
    $countOnlyPromptCount -ne 0 -or
    $countOnlyDoc.SelectSingleNode('/Body/Transaction/ApplyTax') -ne $null) {
    throw 'Count-only preview mutated data or prompted for legacy ApplyTax'
}

Write-Output 'XML serialization checks passed.'
