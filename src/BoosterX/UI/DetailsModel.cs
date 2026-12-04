using System;
using System.Text;
using BoosterX.Core;
using BoosterX.Internal.Json;

namespace BoosterX.UI;

[Serializable]
[JsonObject(MemberSerialization = (MemberSerialization)1)]
public class DetailsModel
{
	protected internal string _state;

	protected internal string _stateUrl;

	protected internal string _name;

	protected internal string _details;

	protected internal string _detailsUrl;

	[JsonProperty("state", NullValueHandling = (NullValueHandling)1)]
	public string State
	{
		get
		{
			return _state;
		}
		set
		{
			if (!TryGetValue(value, out _state, flag2: false, 128, null))
			{
				throw new BoosterXException12("State", 0, 128);
			}
		}
	}

	[JsonProperty("state_url", NullValueHandling = (NullValueHandling)1)]
	public string StateUrl
	{
		get
		{
			return _stateUrl;
		}
		set
		{
			if (!TryGetValue(value, out _stateUrl, flag2: false, 256, null))
			{
				throw new BoosterXException12(256);
			}
			if (!ValidateString(_stateUrl))
			{
				throw new ArgumentException("Url must be a valid URI");
			}
		}
	}

	[JsonProperty("name", NullValueHandling = (NullValueHandling)1)]
	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (!TryGetValue(value, out _name, flag2: false, 256, null))
			{
				throw new BoosterXException12(256);
			}
		}
	}

	[JsonProperty("details", NullValueHandling = (NullValueHandling)1)]
	public string Details
	{
		get
		{
			return _details;
		}
		set
		{
			if (!TryGetValue(value, out _details, flag2: false, 128, null))
			{
				throw new BoosterXException12(128);
			}
		}
	}

	[JsonProperty("details_url", NullValueHandling = (NullValueHandling)1)]
	public string DetailsUrl
	{
		get
		{
			return _detailsUrl;
		}
		set
		{
			if (!TryGetValue(value, out _detailsUrl, flag2: false, 256, null))
			{
				throw new BoosterXException12(256);
			}
			if (!ValidateString(_detailsUrl))
			{
				throw new ArgumentException("Url must be a valid URI");
			}
		}
	}

	[JsonProperty("timestamps", NullValueHandling = (NullValueHandling)1)]
	public StartModel Timestamps { get; set; }

	[JsonProperty("assets", NullValueHandling = (NullValueHandling)1)]
	public CoreController Assets { get; set; }

	[JsonProperty("party", NullValueHandling = (NullValueHandling)1)]
	public PrivacyModel Party { get; set; }

	[JsonProperty("secrets", NullValueHandling = (NullValueHandling)1)]
	public EncodingHandler Secrets { get; set; }

	[JsonProperty("type", NullValueHandling = (NullValueHandling)1)]
	public ButtonsOption Type { get; set; }

	[JsonProperty("status_display_type", NullValueHandling = (NullValueHandling)1)]
	public ButtonsOption2 StatusDisplayType { get; set; }

	public bool Validate()
	{
		if (Timestamps != null)
		{
			if (!Timestamps.Start.HasValue)
			{
				return Timestamps.DateTime.HasValue;
			}
			return true;
		}
		return false;
	}

	public bool Validate2()
	{
		return Assets != null;
	}

	public bool Validate3()
	{
		if (Party != null)
		{
			return Party.ID != null;
		}
		return false;
	}

	public bool Validate4()
	{
		if (Secrets != null)
		{
			if (Secrets.Join == null)
			{
				return Secrets.Name2 != null;
			}
			return true;
		}
		return false;
	}

	internal static bool TryGetValue(string value, out string text, bool flag2, int count3, Encoding encoding)
	{
		text = value;
		if (value == null)
		{
			return true;
		}
		string text2 = value.Trim();
		if ((flag2 && !text2.ValidateString(count3, encoding)) || text2.Length > count3)
		{
			return false;
		}
		text = StringExtensions4.FormatText(text2);
		return true;
	}

	internal static bool ValidateString(string value)
	{
		if (string.IsNullOrEmpty(value))
		{
			return true;
		}
		if (!Uri.TryCreate(value, UriKind.Absolute, out var _))
		{
			return false;
		}
		return true;
	}

	public static implicit operator bool(DetailsModel detailsModel)
	{
		return detailsModel != null;
	}

	internal virtual bool IsValidButtonsModel(ButtonsModel buttonsModel)
	{
		if (buttonsModel == null)
		{
			return false;
		}
		if (!(State != buttonsModel.State) && !(StateUrl != buttonsModel.StateUrl) && !(Details != buttonsModel.Details) && !(Name != buttonsModel.Name) && !(DetailsUrl != buttonsModel.DetailsUrl) && Type == buttonsModel.Type)
		{
			if (Timestamps != null)
			{
				if (buttonsModel.Timestamps == null || buttonsModel.Timestamps.Start2 != Timestamps.Start2 || buttonsModel.Timestamps.End != Timestamps.End)
				{
					return false;
				}
			}
			else if (buttonsModel.Timestamps != null)
			{
				return false;
			}
			if (Secrets != null)
			{
				if (buttonsModel.Secrets == null || buttonsModel.Secrets.Join != Secrets.Join || buttonsModel.Secrets.Name2 != Secrets.Name2)
				{
					return false;
				}
			}
			else if (buttonsModel.Secrets != null)
			{
				return false;
			}
			if (Party != null)
			{
				if (buttonsModel.Party == null || buttonsModel.Party.ID != Party.ID || buttonsModel.Party.Count2 != Party.Count2 || buttonsModel.Party.Count != Party.Count || buttonsModel.Party.Privacy != Party.Privacy)
				{
					return false;
				}
			}
			else if (buttonsModel.Party != null)
			{
				return false;
			}
			if (Assets != null)
			{
				if (buttonsModel.Assets == null || buttonsModel.Assets.LargeImage != Assets.LargeImage || buttonsModel.Assets.LargeText != Assets.LargeText || buttonsModel.Assets.LargeUrl != Assets.LargeUrl || buttonsModel.Assets.SmallImage != Assets.SmallImage || buttonsModel.Assets.SmallText != Assets.SmallText || buttonsModel.Assets.SmallUrl != Assets.SmallUrl)
				{
					return false;
				}
			}
			else if (buttonsModel.Assets != null)
			{
				return false;
			}
			return true;
		}
		return false;
	}

	public ButtonsModel GetButtonsModel()
	{
		ButtonsModel buttonsModel = new ButtonsModel();
		buttonsModel.State = State;
		buttonsModel.Name = Name;
		buttonsModel.StateUrl = StateUrl;
		buttonsModel.Details = Details;
		buttonsModel.DetailsUrl = DetailsUrl;
		buttonsModel.Type = Type;
		buttonsModel.StatusDisplayType = StatusDisplayType;
		buttonsModel.Party = ((!Validate3()) ? Party : null);
		buttonsModel.Secrets = ((!Validate4()) ? Secrets : null);
		if (Validate2())
		{
			buttonsModel.Assets = new CoreController
			{
				SmallImage = Assets.SmallImage,
				SmallText = Assets.SmallText,
				SmallUrl = Assets.SmallUrl,
				LargeImage = Assets.LargeImage,
				LargeText = Assets.LargeText,
				LargeUrl = Assets.LargeUrl
			};
		}
		if (Validate())
		{
			buttonsModel.Timestamps = new StartModel();
			if (Timestamps.Start.HasValue)
			{
				buttonsModel.Timestamps.Start = Timestamps.Start;
			}
			if (Timestamps.DateTime.HasValue)
			{
				buttonsModel.Timestamps.DateTime = Timestamps.DateTime;
			}
		}
		return buttonsModel;
	}
}
