using System.Collections.Generic;
using System.Windows.Media;

namespace BoosterX.Core;

internal sealed class NotUsingService
{
	public static List<QuestionModel> GetQuestionModel()
	{
		List<QuestionModel> list = new List<QuestionModel>
		{
			new QuestionModel
			{
				Name = "QVisuals2",
				Grad1 = (Color)ColorConverter.ConvertFromString("#231463"),
				Grad2 = (Color)ColorConverter.ConvertFromString("#48359B"),
				Grad3 = (Color)ColorConverter.ConvertFromString("#6E58D5"),
				MainButton = "IDontCare",
				RedButton = "ICare",
				Image = "/Resources/Assets/Images/Questions/Visuals.png"
			},
			new QuestionModel
			{
				Name = "QUpdates2",
				Grad1 = (Color)ColorConverter.ConvertFromString("#531463"),
				Grad2 = (Color)ColorConverter.ConvertFromString("#62359B"),
				Grad3 = (Color)ColorConverter.ConvertFromString("#7958D5"),
				MainButton = "dodisable",
				RedButton = "Dont",
				Image = "/Resources/Assets/Images/Questions/Update.png"
			},
			new QuestionModel
			{
				Name = "QBluetooth",
				Grad1 = (Color)ColorConverter.ConvertFromString("#141C63"),
				Grad2 = (Color)ColorConverter.ConvertFromString("#35399B"),
				Grad3 = (Color)ColorConverter.ConvertFromString("#5874D5"),
				MainButton = "NotUsing",
				RedButton = "IUse",
				Image = "/Resources/Assets/Images/Questions/Bluetooth.png"
			},
			new QuestionModel
			{
				Name = "QAlttab",
				Grad1 = (Color)ColorConverter.ConvertFromString("#231463"),
				Grad2 = (Color)ColorConverter.ConvertFromString("#48359B"),
				Grad3 = (Color)ColorConverter.ConvertFromString("#6E58D5"),
				MainButton = "IDontMind",
				RedButton = "IDoMind",
				Image = "/Resources/Assets/Images/Questions/AltTab.png"
			},
			new QuestionModel
			{
				Name = "QXBOX",
				Grad1 = (Color)ColorConverter.ConvertFromString("#531463"),
				Grad2 = (Color)ColorConverter.ConvertFromString("#62359B"),
				Grad3 = (Color)ColorConverter.ConvertFromString("#7958D5"),
				MainButton = "IDontPlay",
				RedButton = "IDoPlay",
				Image = "/Resources/Assets/Images/Questions/XBOX.png"
			},
			new QuestionModel
			{
				Name = "QGameBar",
				Grad1 = (Color)ColorConverter.ConvertFromString("#141C63"),
				Grad2 = (Color)ColorConverter.ConvertFromString("#35399B"),
				Grad3 = (Color)ColorConverter.ConvertFromString("#5874D5"),
				MainButton = "no",
				RedButton = "yes",
				Image = "/Resources/Assets/Images/Questions/GameBar.png"
			},
			new QuestionModel
			{
				Name = "QPrinter",
				Grad1 = (Color)ColorConverter.ConvertFromString("#231463"),
				Grad2 = (Color)ColorConverter.ConvertFromString("#48359B"),
				Grad3 = (Color)ColorConverter.ConvertFromString("#6E58D5"),
				MainButton = "NotUsing",
				RedButton = "IUse",
				Image = "/Resources/Assets/Images/Questions/Printer.png"
			}
		};
		if (BackEndService.IsEnabled19)
		{
			list.Add(new QuestionModel
			{
				Name = "QNvidia2",
				Grad1 = (Color)ColorConverter.ConvertFromString("#141C63"),
				Grad2 = (Color)ColorConverter.ConvertFromString("#35399B"),
				Grad3 = (Color)ColorConverter.ConvertFromString("#5874D5"),
				MainButton = "DoSetUp",
				RedButton = "Dont",
				Image = "/Resources/Assets/Images/Questions/Nvidia.png"
			});
		}
		list.Add(new QuestionModel
		{
			Name = "QFinal",
			Grad1 = (Color)ColorConverter.ConvertFromString("#231463"),
			Grad2 = (Color)ColorConverter.ConvertFromString("#48359B"),
			Grad3 = (Color)ColorConverter.ConvertFromString("#6E58D5"),
			MainButton = "apply",
			RedButton = string.Empty,
			Image = "/Resources/Assets/Images/Questions/Final.png"
		});
		return list;
	}
}
