using System;
using System.Collections.Generic;

namespace ReloadersWorkShop;

// Registry of the batch editor fields whose visibility can be controlled per caliber.
// To add or remove a field, edit the table below (and create the controls in cBatchForm).
public static class cBatchFields
{
	public class cField
	{
		public string Key;

		public string Caption;

		// Names of the cBatchForm members (labels, inputs, unit labels) that make up the field.
		public string[] Controls;

		public cField(string key, string caption, params string[] controls)
		{
			Key = key;
			Caption = caption;
			Controls = controls;
		}
	}

	public static readonly cField[] Fields = new cField[]
	{
		new cField("UserID", "User Batch ID", "label3", "UserIDTextBox"),
		new cField("CaseTrimLength", "Case Trim Length", "label1", "CaseTrimLengthTextBox", "TrimLengthMeasurementLabel"),
		new cField("COAL", "COAL", "label9", "COALTextBox", "COLMeasurementLabel"),
		new cField("CBTO", "CBTO", "label20", "CBTOTextBox", "CBTOMeasurementLabel"),
		new cField("Headspace", "Headspace", "label16", "HeadSpaceTextBox", "HeadspaceMeasurementLabel"),
		new cField("BulletDiameter", "Bullet Diameter", "label28", "BulletDiameterTextBox", "BulletDiameterMeasurementLabel"),
		new cField("NeckSize", "Neck Sized To", "label17", "NeckSizeTextBox", "NeckSizeMeasurementLabel"),
		new cField("NeckWall", "Neck Wall Thickness", "label21", "NeckWallTextBox", "NeckWallMeasurementLabel"),
		new cField("NeckTension", "Neck Tension", "label24", "NeckTensionlabel"),
		new cField("CasesFired", "Cases Fired", "label5", "TimesFiredTextBox", "TimesFiredLabel"),
		new cField("SizingType", "Sizing Type (Full-Length / Neck / Expanded)", "FullLengthSizedRadioButton", "NeckSizedRadioButton", "ExpandedNeckRadioButton"),
		new cField("JumpSet", "Jump Set", "JumpSetCheckBox"),
		new cField("Jump", "Jump", "JumpLabel", "JumpTextBox", "JumpMeasurementLabel"),
		new cField("GasCheck", "Gas Check", "GasCheckCheckBox"),
		new cField("NeckTurned", "Neck Turned", "NeckTurnedCheckBox"),
		new cField("Annealed", "Annealed", "AnnealedCheckBox"),
		new cField("ModifiedBullet", "Modified Bullet", "ModifiedBulletCheckBox"),
		new cField("CrimpType", "Crimp Type", "CrimpTypeLabel", "CrimpTypeCombo"),
		new cField("CrimpDie", "Crimp Die", "CrimpDieLabel", "CrimpDieCombo"),
		new cField("CrimpDiameter", "Crimp Diameter", "CrimpDiameterLabel", "CrimpDiameterTextBox", "CrimpDiameterMeasurementLabel"),
		new cField("BaseToShoulder", "Cartridge Base to Shoulder Length", "BaseToShoulderLabel", "BaseToShoulderTextBox", "BaseToShoulderMeasurementLabel"),
		new cField("OldPrimers", "Old Primers", "OldPrimersCheckBox"),
		new cField("OldPowder", "Old Powder", "OldPowderCheckBox"),
		new cField("CaseLube", "Case Lube", "CaseLubeLabel", "CaseLubeCombo"),
		new cField("ExpanderType", "Expander Type", "ExpanderTypeLabel", "ExpanderTypeCombo"),
		new cField("ExpanderDiameter", "Expander Diameter", "ExpanderDiameterLabel", "ExpanderDiameterTextBox", "ExpanderDiameterMeasurementLabel"),
		new cField("Costs", "Cartridge / Batch Cost", "label10", "CartridgeCostLabel", "label13", "BatchCostLabel"),
		new cField("Notes", "Notes", "NotesLabel", "NotesTextBox")
	};

	public static HashSet<string> Parse(string hidden)
	{
		HashSet<string> set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		if (!string.IsNullOrEmpty(hidden))
		{
			foreach (string item in hidden.Split(';'))
			{
				if (item.Length > 0)
				{
					set.Add(item);
				}
			}
		}
		return set;
	}

	public static string Join(IEnumerable<string> keys)
	{
		return string.Join(";", keys);
	}
}
