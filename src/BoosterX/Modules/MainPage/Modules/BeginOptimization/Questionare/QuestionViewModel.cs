using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using BoosterX.Core;
using BoosterX.Modules.Common.Utils.UI;
using BoosterX.Modules.Tweaking;

namespace BoosterX.Modules.MainPage.Modules.BeginOptimization.Questionare;

internal sealed class QuestionViewModel
{
	private QuestionPage _questionPage;

	private List<QuestionModel> _list;

	private RelayCommand _redButton;

	private RelayCommand _mainButton;

	private RelayCommand _backButton;

	private int _count = -1;

	private bool _isEnabled;

	private Image _image;

	private bool _isEnabled2;

	private Image _image2;

	private bool _isEnabled3;

	private TimeSpan _duration = TimeSpan.FromSeconds(0.2);

	public RelayCommand RedButton => _redButton ?? (_redButton = new RelayCommand(ExecuteRedButton));

	public RelayCommand MainButton => _mainButton ?? (_mainButton = new RelayCommand(ExecuteMainButton));

	public RelayCommand BackButton => _backButton ?? (_backButton = new RelayCommand(ExecuteBackButton));

	public QuestionViewModel(QuestionPage questionPage)
	{
		_questionPage = questionPage;
		_list = NotUsingService.GetQuestionModel();
		RedButtonBoolean(enabled: true);
	}

	public Image GetImage()
	{
		if (_image == null)
		{
			_image = _questionPage.Image1;
		}
		Image image = _image;
		_isEnabled = !_isEnabled;
		_image = (_isEnabled ? _questionPage.Image2 : _questionPage.Image1);
		return image;
	}

	public Image GetImage2()
	{
		if (_image2 == null)
		{
			_image2 = _questionPage.Image1;
		}
		Image image = _image2;
		_isEnabled2 = !_isEnabled2;
		_image2 = (_isEnabled2 ? _questionPage.Image2 : _questionPage.Image1);
		return image;
	}

	private async void RedButtonBoolean(bool enabled)
	{
		_isEnabled3 = true;
		if (_count == _list.Count() - 1)
		{
			Application.Current.Dispatcher.Invoke(delegate
			{
				OptimizationStartHelper.RunAction();
			});
			return;
		}
		if (_count != -1)
		{
			_list[_count].IsChecked = enabled;
		}
		_count++;
		if (_count != _list.Count() - 1 && _questionPage.RedButton.Opacity == 0.0)
		{
			VisualUtils.GoVisibleNoWait(_questionPage.RedButton);
			_questionPage.RedButton.IsEnabled = true;
		}
		if (_count == _list.Count() - 1)
		{
			VisualUtils.GoDarkNoWait(_questionPage.RedButton);
			_questionPage.RedButton.IsEnabled = false;
			RunAction9();
		}
		if (_count != 0)
		{
			RunAction6();
		}
		RunAction();
		RunAction5();
		RunAction3();
		await Task.Delay(400);
		_isEnabled3 = false;
	}

	private async void BackButton2()
	{
		_isEnabled3 = true;
		_count--;
		if (_count == -1)
		{
			Application.Current.Dispatcher.Invoke(delegate
			{
				NavigationService.GetInstance().Navigate<BeginOptimization>(NavigationService.GetInstance().GetFrame(), flag: false);
			});
			return;
		}
		if (!_questionPage.RedButton.IsEnabled)
		{
			VisualUtils.GoVisibleNoWait(_questionPage.RedButton);
			_questionPage.RedButton.IsEnabled = true;
		}
		RunAction8();
		RunAction2();
		RunAction7();
		RunAction4();
		await Task.Delay(400);
		_isEnabled3 = false;
	}

	private async void RunAction()
	{
		VisualUtils.TextChangeTime(_questionPage.Text1, _list[_count].Question, _duration);
		await Task.Delay(50);
		VisualUtils.TextChangeTime(_questionPage.Text2, _list[_count].Description, _duration);
		await Task.Delay(50);
		VisualUtils.TextChangeTime(_questionPage.Text3, _list[_count].Nuance, _duration);
		await Task.Delay(50);
		UpdateStatusText();
	}

	private async void RunAction2()
	{
		UpdateStatusText();
		await Task.Delay(50);
		VisualUtils.TextChangeTime(_questionPage.Text3, _list[_count].Nuance, _duration);
		await Task.Delay(50);
		VisualUtils.TextChangeTime(_questionPage.Text2, _list[_count].Description, _duration);
		await Task.Delay(50);
		VisualUtils.TextChangeTime(_questionPage.Text1, _list[_count].Question, _duration);
	}

	private void UpdateStatusText()
	{
		VisualUtils.TextChangeTime(_questionPage.MainButtonText, _list[_count].MainButton, _duration);
		VisualUtils.TextChangeTime(_questionPage.RedButtonText, _list[_count].RedButton, _duration);
	}

	private async void RunAction3()
	{
		await Task.Run(delegate
		{
		});
	}

	private async void RunAction4()
	{
		await Task.Run(delegate
		{
		});
	}

	private async void RunAction5()
	{
		await Task.Run((Action)UpdateUi);
	}

	private async void RunAction6()
	{
		await Task.Run((Action)AnimateLayout2);
	}

	private async void RunAction7()
	{
		await Task.Run((Action)UpdateUi2);
	}

	private async void RunAction8()
	{
		await Task.Run((Action)AnimateLayout4);
	}

	private void RunAction9()
	{
		TweakingStateViewModel2.QuestionViewModel = this;
		TweakingStateViewModel2.IsEnabled = true;
	}

	public QuestionModel CreateQuestionModel(string value)
	{
		return _list.Find((QuestionModel questionModel20) => questionModel20.Name == value);
	}

	private void ExecuteRedButton(object value)
	{
		if (!_isEnabled3)
		{
			RedButtonBoolean(enabled: false);
		}
	}

	private void ExecuteMainButton(object value)
	{
		if (!_isEnabled3)
		{
			RedButtonBoolean(enabled: true);
		}
	}

	private void ExecuteBackButton(object value)
	{
		if (!_isEnabled3)
		{
			BackButton2();
		}
	}

	private void UpdateUi()
	{
		Application.Current.Dispatcher.Invoke(AnimateLayout);
	}

	private void AnimateLayout()
	{
		Image image = GetImage2();
		image.Source = new BitmapImage(new Uri("pack://application:,,," + _list[_count].Image));
		VisualUtils.AnimateMargin(image, TimeSpan.FromSeconds(0.25), new Thickness(320.0, 0.0, 0.0, 0.0), new Thickness(0.0, 0.0, 0.0, 0.0));
		VisualUtils.GoVisibleNoWait(image, TimeSpan.FromSeconds(0.25));
		VisualUtils.ChangeValueAnim(image, TimeSpan.FromSeconds(0.25), FrameworkElement.WidthProperty, 300.0);
	}

	private void AnimateLayout2()
	{
		Image image = GetImage();
		VisualUtils.AnimateMargin(image, TimeSpan.FromSeconds(0.25), new Thickness(0.0, 0.0, 0.0, 0.0), new Thickness(0.0, 0.0, 320.0, 0.0));
		VisualUtils.GoDarkNoWait(image, TimeSpan.FromSeconds(0.25));
		VisualUtils.ChangeValueAnim(image, TimeSpan.FromSeconds(0.25), FrameworkElement.WidthProperty, 100.0);
	}

	private void UpdateUi2()
	{
		Application.Current.Dispatcher.Invoke(AnimateLayout3);
	}

	private void AnimateLayout3()
	{
		Image image = GetImage2();
		image.Source = new BitmapImage(new Uri("pack://application:,,," + _list[_count].Image));
		VisualUtils.AnimateMargin(image, TimeSpan.FromSeconds(0.25), new Thickness(0.0, 0.0, 320.0, 0.0), new Thickness(0.0, 0.0, 0.0, 0.0));
		VisualUtils.GoVisibleNoWait(image, TimeSpan.FromSeconds(0.25));
		VisualUtils.ChangeValueAnim(image, TimeSpan.FromSeconds(0.25), FrameworkElement.WidthProperty, 300.0);
	}

	private void AnimateLayout4()
	{
		Image image = GetImage();
		VisualUtils.AnimateMargin(image, TimeSpan.FromSeconds(0.25), new Thickness(0.0, 0.0, 0.0, 0.0), new Thickness(320.0, 0.0, 0.0, 0.0));
		VisualUtils.GoDarkNoWait(image, TimeSpan.FromSeconds(0.25));
		VisualUtils.ChangeValueAnim(image, TimeSpan.FromSeconds(0.25), FrameworkElement.WidthProperty, 100.0);
	}
}
