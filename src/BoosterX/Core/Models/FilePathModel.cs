using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace BoosterX.Core;

public sealed class FilePathModel : ObservableViewModelBase
{
	public List<NameModel7> List = new List<NameModel7>();

	public string FilePath { get; private set; }

	public Encoding Encoding { get; set; } = Encoding.UTF8;


	public FilePathModel(string value)
	{
		if (!File.Exists(value))
		{
			if (!Directory.Exists(Path.GetDirectoryName(value)))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(value));
			}
			File.Create(value).FlushAsync();
		}
		FilePath = value;
		SetFilePath(value);
	}

	public void ResetState()
	{
		List.Clear();
		RunAction2();
	}

	public void AddEntry(NameModel7 nameModel7)
	{
		if (List != null && List.Any((NameModel7 nameModel75) => nameModel75.Name == nameModel7.Name))
		{
			List.Find((NameModel7 nameModel76) => nameModel76.Name == nameModel7.Name).Value = nameModel7.Value;
		}
		List.Add(nameModel7);
		RunAction3();
	}

	public void RemoveEntry(NameModel7 nameModel7)
	{
		if (List == null || List.Count == 0)
		{
			return;
		}
		if (List.Any((NameModel7 nameModel72) => nameModel72.Name == nameModel7.Name))
		{
			List.Remove(List.Find((NameModel7 nameModel73) => nameModel73.Name == nameModel7.Name));
			OnPropertyChanged("CVars");
			RunAction3();
		}
		else
		{
			List.Remove(nameModel7);
			RunAction3();
		}
	}

	public void RunActionInt32(int value)
	{
		List.RemoveAt(value);
	}

	public void ApplyCVars<CVars>(CVars item) where CVars : IEnumerable<NameModel7>
	{
		List = item.ToList();
	}

	public void RunAction2()
	{
		SetFilePath(FilePath);
	}

	public void SetFilePath(string value)
	{
		if (value != FilePath)
		{
			FilePath = value;
		}
		FileStream fileStream = new FileStream(value, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
		try
		{
			byte[] array = new byte[fileStream.Length];
			int num = 0;
			int num2 = array.Length;
			while (num2 > 0)
			{
				int num3;
				if ((num3 = fileStream.Read(array, 0, array.Length)) > 0)
				{
					num += num3;
					num2 -= num3;
				}
			}
			string[] array2 = Encoding.GetString(array, 0, num).Split(new string[1] { "\n" }, StringSplitOptions.RemoveEmptyEntries);
			foreach (string value2 in array2)
			{
				List.Add(new NameModel7(value2));
				OnPropertyChanged("CVars");
			}
			fileStream.Close();
		}
		finally
		{
			((IDisposable)fileStream).Dispose();
		}
	}

	public void RunAction3()
	{
		CleanupResources(FilePath);
	}

	public void CleanupResources(string value)
	{
		FileStream fileStream = new FileStream(value, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite);
		try
		{
			if (fileStream.Length > 0L)
			{
				fileStream.SetLength(0L);
			}
			byte[] array = BuildText();
			int num = 0;
			int num2 = array.Length;
			while (num2 > 0)
			{
				int num3 = ((num2 > 14456) ? 14456 : num2);
				fileStream.Write(array, num, num3);
				num2 -= num3;
				num += num3;
			}
			fileStream.Close();
		}
		finally
		{
			((IDisposable)fileStream).Dispose();
		}
	}

	public byte[] BuildText()
	{
		StringBuilder stringBuilder = new StringBuilder();
		foreach (NameModel7 item in List)
		{
			stringBuilder.Append($"{item}\n");
		}
		return Encoding.GetBytes(stringBuilder.ToString());
	}

	public void ResetState2()
	{
		if (List.Count > 0)
		{
			List.Clear();
		}
		List = new List<NameModel7>
		{
			new NameModel7("viewmodel_fov", 68),
			new NameModel7("viewmodel_offset_x", 2.5),
			new NameModel7("viewmodel_offset_y", 0),
			new NameModel7("viewmodel_offset_z", -1.5),
			new NameModel7("viewmodel_recoil", 0),
			new NameModel7("viewmodel_presetpos", 3),
			new NameModel7("cl_viewmodel_shift_left_amt", 1.5),
			new NameModel7("cl_viewmodel_shift_right_amt", 0.75),
			new NameModel7("cl_bob_lower_amt", 21),
			new NameModel7("cl_bobamt_lat", 0.33),
			new NameModel7("cl_bobamt_vert", 0.14),
			new NameModel7("cl_bobcycle", 0.98),
			new NameModel7("cl_autowepswitch", 0),
			new NameModel7("cl_crosshair_outlinethickness", 1),
			new NameModel7("cl_autohelp", 0),
			new NameModel7("cl_showhelp", 0),
			new NameModel7("cl_cmdrate", 128),
			new NameModel7("cl_updaterate", 128),
			new NameModel7("cl_interp_ratio", 1),
			new NameModel7("cl_interp", 0),
			new NameModel7("cl_lagcompensation", 1),
			new NameModel7("cl_predict", 1),
			new NameModel7("cl_predictweapons", 1),
			new NameModel7("cl_forcepreload", 1),
			new NameModel7("tickrate", 128),
			new NameModel7("m_rawinput", 1),
			new NameModel7("m_mouseaccel1", 0),
			new NameModel7("m_mouseaccel2", 0),
			new NameModel7("fps_max", 0),
			new NameModel7("r_dynamic", 1),
			new NameModel7("r_drawtracers_firstperson", 0),
			new NameModel7("r_eyegloss", 0),
			new NameModel7("r_eyemove", 0),
			new NameModel7("r_eyeshift_x", 0),
			new NameModel7("r_eyeshift_y", 0),
			new NameModel7("r_eyeshift_z", 0),
			new NameModel7("r_eyesize", 0),
			new NameModel7("snd_mix_async", 1),
			new NameModel7("snd_mixahead", 1),
			new NameModel7("snd_stream", 1),
			new NameModel7("joystick", 1),
			new NameModel7("joystick_force_disabled", 1),
			new NameModel7("joystick_force_disabled_set_from_options", 1),
			new NameModel7("host_writeconfig", null)
		};
	}
}
