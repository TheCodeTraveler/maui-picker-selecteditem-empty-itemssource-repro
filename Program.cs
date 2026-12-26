using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Handlers;

DispatcherProvider.SetCurrent(new ImmediateDispatcher());
Console.WriteLine($"Microsoft.Maui.Controls {typeof(Picker).Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion}");

Run("Empty ObservableCollection, filled later", new ObservableCollection<string>(), trip =>
{
	trip.Cities?.Add("Lisbon");
	trip.Cities?.Add("Kyoto");
});
Run("Empty list, replaced later", new List<string>(), trip => trip.Cities = ["Lisbon", "Kyoto"]);
Run("Full list from the start", ["Lisbon", "Kyoto"], trip => { });
Run("ItemsSource null until loaded", null, trip => trip.Cities = ["Lisbon", "Kyoto"]);

static void Run(string caseName, IList<string>? citiesAtStart, Action<TripViewModel> loadCities)
{
	var trip = new TripViewModel { City = "Kyoto", Cities = citiesAtStart };

	var picker = new Picker();
	picker.SetBinding(Picker.ItemsSourceProperty, static (TripViewModel trip) => trip.Cities);
	picker.SetBinding(Picker.SelectedItemProperty, static (TripViewModel trip) => trip.City, BindingMode.TwoWay);
	picker.BindingContext = trip;

	var cityBeforeHandler = trip.City;

	// A running app creates the handler when it shows the page
	picker.Handler = new PickerHandlerWithoutNativeView();
	var cityAfterHandler = trip.City;

	loadCities(trip);

	var result = trip.City is "Kyoto" && picker.SelectedItem is "Kyoto" ? "KEPT" : "LOST";
	Console.WriteLine($"""

		[{result}] {caseName}
		  expected: view model Kyoto, Picker Kyoto
		  observed: view model {trip.City ?? "null"}, Picker {picker.SelectedItem ?? "null"}
		  handler set: view model {cityBeforeHandler ?? "null"} -> {cityAfterHandler ?? "null"}
		""");
}

sealed class TripViewModel : INotifyPropertyChanged
{
	public event PropertyChangedEventHandler? PropertyChanged;

	public string? City
	{
		get;
		set => SetAndNotify(ref field, value);
	}

	public IList<string>? Cities
	{
		get;
		set => SetAndNotify(ref field, value);
	}

	void SetAndNotify<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
	{
		field = value;
		PropertyChanged?.Invoke(this, new(propertyName));
	}
}

// .NET MAUI's own PickerHandler and mapper. Only the native view is missing on plain .NET.
sealed class PickerHandlerWithoutNativeView : PickerHandler
{
	protected override object CreatePlatformView() => new();
}

// A console app has no UI thread, so bindings apply on the calling thread
sealed class ImmediateDispatcher : IDispatcherProvider, IDispatcher
{
	public bool IsDispatchRequired => false;
	public IDispatcher GetForCurrentThread() => this;
	public bool Dispatch(Action action)
	{
		action();
		return true;
	}
	public bool DispatchDelayed(TimeSpan delay, Action action) => Dispatch(action);
	public IDispatcherTimer CreateTimer() => throw new NotSupportedException();
}
