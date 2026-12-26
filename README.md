# .NET MAUI: `Picker` writes null to a two-way bound `SelectedItem` while its list is still empty

A page shows a saved city while its list of cities loads. When the `Picker` gets its handler,
it sets `SelectedItem` to null. The binding writes that null to the view model, so the saved value is lost.

Setting the handler does this since 10.0.100. On 10.0.90, an empty `ObservableCollection` that is filled later keeps the value.

This repository is the repro for a dotnet/maui bug report.

## Run it

With the .NET 11.0.100 SDK, no workload needed:

```sh
dotnet run -c Release
```

On another .NET MAUI version, for example:

```sh
dotnet run -c Release -p:MauiVersion=10.0.90
```

It is a plain `net11.0` console app. It uses .NET MAUI's own `PickerHandler` and mapper.
Only the native view is missing.

## Expected and actual on 11.0.20

Every case starts with the saved value `Kyoto`. `ItemsSource` is bound before `SelectedItem`.

| Case | | Expected | Actual |
| --- | --- | --- | --- |
| Empty `ObservableCollection`, filled later | bug | `Kyoto` | null |
| Empty list, replaced later | bug | `Kyoto` | null |
| Full list from the start | control | `Kyoto` | `Kyoto` |
| `ItemsSource` null until loaded | control | `Kyoto` | `Kyoto` |

## Output

```text
Microsoft.Maui.Controls 11.0.20+4858add2c0fdb0fc6ccfff39ee2dfde40b61e78d

[LOST] Empty ObservableCollection, filled later
  expected: view model Kyoto, Picker Kyoto
  observed: view model null, Picker null
  handler set: view model Kyoto -> null

[LOST] Empty list, replaced later
  expected: view model Kyoto, Picker Kyoto
  observed: view model null, Picker null
  handler set: view model Kyoto -> null

[KEPT] Full list from the start
  expected: view model Kyoto, Picker Kyoto
  observed: view model Kyoto, Picker Kyoto
  handler set: view model Kyoto -> Kyoto

[KEPT] ItemsSource null until loaded
  expected: view model Kyoto, Picker Kyoto
  observed: view model Kyoto, Picker Kyoto
  handler set: view model Kyoto -> Kyoto
```

## Other versions

`KEPT` means the view model and the `Picker` still have `Kyoto`.

| Case | 10.0.90 | 10.0.100 | 10.0.130 | 11.0.20 |
| --- | --- | --- | --- | --- |
| Empty `ObservableCollection`, filled later | KEPT | LOST | LOST | LOST |
| Empty list, replaced later | LOST | LOST | LOST | LOST |
| Full list from the start | KEPT | KEPT | KEPT | KEPT |
| `ItemsSource` null until loaded | LOST | LOST | KEPT | KEPT |

On 10.0.90, setting the handler writes null in none of these cases. The two `LOST` cases lose the value later,
when the list arrives.

On 10.0.90 and 10.0.100, a null `ItemsSource` is not a workaround.

## CI

The [workflow](.github/workflows/repro.yml) has two jobs:

- **11.0.20:** passes only when setting the handler changes the value from `Kyoto` to null in both bug cases,
  and both controls keep it.
- **10.0.90 to 10.0.100:** passes only when the empty `ObservableCollection` case keeps the value on 10.0.90
  and loses it on 10.0.100, and a full list keeps it on both.

## Versions

- .NET SDK 11.0.100
- Microsoft.Maui.Controls 11.0.20, and 10.0.90, 10.0.100 and 10.0.130 as listed above
