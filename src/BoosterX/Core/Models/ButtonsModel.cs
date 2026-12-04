using BoosterX.Internal.Json;
using BoosterX.UI;

namespace BoosterX.Core;

public sealed class ButtonsModel : DetailsModel
{
	[JsonProperty("buttons", NullValueHandling = (NullValueHandling)1)]
	public LabelDto2[] Buttons { get; set; }

	public new bool Validate()
	{
		if (Buttons != null)
		{
			return Buttons.Length != 0;
		}
		return false;
	}

	public ButtonsModel ResolveButtonsModel(string value)
	{
		base.State = value;
		return this;
	}

	public ButtonsModel ResolveButtonsModelString(string value)
	{
		base.StateUrl = value;
		return this;
	}

	public ButtonsModel ResolveButtonsModel2(string value)
	{
		base.Name = value;
		return this;
	}

	public ButtonsModel ResolveButtonsModel3(string value)
	{
		base.Details = value;
		return this;
	}

	public ButtonsModel ResolveButtonsModel4(string value)
	{
		base.DetailsUrl = value;
		return this;
	}

	public ButtonsModel ResolveButtonsModelButtonsOption(ButtonsOption buttonsOption)
	{
		base.Type = buttonsOption;
		return this;
	}

	public ButtonsModel ResolveButtonsModelButtonsOption2(ButtonsOption2 buttonsOption2)
	{
		base.StatusDisplayType = buttonsOption2;
		return this;
	}

	public ButtonsModel ResolveButtonsModelStartModel(BoosterX.UI.StartModel startModel)
	{
		base.Timestamps = startModel;
		return this;
	}

	public ButtonsModel ResolveButtonsModelCoreController(BoosterX.UI.CoreController coreController)
	{
		base.Assets = coreController;
		return this;
	}

	public ButtonsModel ResolveButtonsModelPrivacyModel(PrivacyModel privacyModel)
	{
		base.Party = privacyModel;
		return this;
	}

	public ButtonsModel ResolveButtonsModelEncodingHandler(EncodingHandler encodingHandler)
	{
		base.Secrets = encodingHandler;
		return this;
	}

	public ButtonsModel ResolveButtonsModelLabelDto2(LabelDto2 labelDto2, LabelDto2 labelDto22)
	{
		if (labelDto2 != null && labelDto22 != null)
		{
			Buttons = new LabelDto2[2] { labelDto2, labelDto22 };
		}
		else if (labelDto2 == null && labelDto22 == null)
		{
			Buttons = null;
		}
		else
		{
			Buttons = new LabelDto2[1] { labelDto2 ?? labelDto22 };
		}
		return this;
	}

	public new ButtonsModel GetButtonsModel()
	{
		return new ButtonsModel
		{
			State = ((_state != null) ? (_state.Clone() as string) : null),
			Name = ((_name != null) ? (_name.Clone() as string) : null),
			StateUrl = ((_stateUrl != null) ? (_stateUrl.Clone() as string) : null),
			Details = ((_details != null) ? (_details.Clone() as string) : null),
			DetailsUrl = ((_detailsUrl != null) ? (_detailsUrl.Clone() as string) : null),
			Type = base.Type,
			StatusDisplayType = base.StatusDisplayType,
			Buttons = ((!Validate()) ? null : (Buttons.Clone() as LabelDto2[])),
			Secrets = ((!Validate4()) ? null : new EncodingHandler
			{
				Join = ((base.Secrets.Join != null) ? (base.Secrets.Join.Clone() as string) : null),
				Name2 = ((base.Secrets.Name2 != null) ? (base.Secrets.Name2.Clone() as string) : null)
			}),
			Timestamps = ((!base.Validate()) ? null : new BoosterX.UI.StartModel
			{
				Start = base.Timestamps.Start,
				DateTime = base.Timestamps.DateTime
			}),
			Assets = ((!Validate2()) ? null : new BoosterX.UI.CoreController
			{
				LargeImage = ((base.Assets.LargeImage != null) ? (base.Assets.LargeImage.Clone() as string) : null),
				LargeText = ((base.Assets.LargeText != null) ? (base.Assets.LargeText.Clone() as string) : null),
				LargeUrl = ((base.Assets.LargeUrl != null) ? (base.Assets.LargeUrl.Clone() as string) : null),
				SmallImage = ((base.Assets.SmallImage != null) ? (base.Assets.SmallImage.Clone() as string) : null),
				SmallText = ((base.Assets.SmallText != null) ? (base.Assets.SmallText.Clone() as string) : null),
				SmallUrl = ((base.Assets.SmallUrl != null) ? (base.Assets.SmallUrl.Clone() as string) : null)
			}),
			Party = ((!Validate3()) ? null : new PrivacyModel
			{
				ID = base.Party.ID,
				Count = base.Party.Count,
				Count2 = base.Party.Count2,
				Privacy = base.Party.Privacy
			})
		};
	}

	internal ButtonsModel ResolveButtonsModelDetailsModel(DetailsModel detailsModel)
	{
		_state = detailsModel.State;
		_name = detailsModel.Name;
		_stateUrl = detailsModel.StateUrl;
		_details = detailsModel.Details;
		_detailsUrl = detailsModel.DetailsUrl;
		base.Type = detailsModel.Type;
		base.StatusDisplayType = detailsModel.StatusDisplayType;
		base.Party = detailsModel.Party;
		base.Timestamps = detailsModel.Timestamps;
		base.Secrets = detailsModel.Secrets;
		if (detailsModel.Validate2())
		{
			if (!Validate2())
			{
				base.Assets = detailsModel.Assets;
			}
			else
			{
				base.Assets.ApplyCoreController(detailsModel.Assets);
			}
		}
		else
		{
			base.Assets = null;
		}
		return this;
	}

	internal override bool IsValidButtonsModel(ButtonsModel buttonsModel)
	{
		if (!base.IsValidButtonsModel(buttonsModel))
		{
			return false;
		}
		if ((Buttons == null) ^ (buttonsModel.Buttons == null))
		{
			return false;
		}
		if (Buttons != null)
		{
			if (Buttons.Length != buttonsModel.Buttons.Length)
			{
				return false;
			}
			for (int i = 0; i < Buttons.Length; i++)
			{
				LabelDto2 labelDto = Buttons[i];
				LabelDto2 labelDto2 = buttonsModel.Buttons[i];
				if (labelDto.Label != labelDto2.Label || labelDto.Url != labelDto2.Url)
				{
					return false;
				}
			}
		}
		return true;
	}

	public static implicit operator bool(ButtonsModel buttonsModel)
	{
		return buttonsModel != null;
	}
}
