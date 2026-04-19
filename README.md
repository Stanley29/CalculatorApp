# CalculatorApp (WPF, MVVM)

A simple calculator application implemented using Windows Presentation Foundation (WPF) and the MVVM architectural pattern.  
The project demonstrates clean separation of concerns, command-based interaction, data binding, and XAML-driven UI composition.

---

## Features

- Basic arithmetic operations: addition, subtraction, multiplication, division  
- MVVM architecture without code-behind logic  
- RelayCommand implementation for UI actions  
- Clean data binding between View and ViewModel  
- XAML-based styling and layout  
- Proper state management for calculator operations  

---

## Project Structure

``` Code

CalculatorApp/
├── App.xaml
├── CalculatorApp.csproj
├── Commands/
│     └── RelayCommand.cs
├── Models/
│     └── CalculatorModel.cs
├── ViewModels/
│     └── MainViewModel.cs
├── Views/
│     └── MainWindow.xaml
├── Styles/
│     └── CalculatorStyles.xaml

```


---

## Technologies Used

- .NET Framework 4.7.2  
- WPF (Windows Presentation Foundation)  
- MVVM pattern  
- XAML for UI layout and styling  

---

## How to Build and Run

1. Open the solution in **Visual Studio 2019/2022**  
2. Ensure the target framework is **.NET Framework 4.7.2**  
3. Build the solution (`Build → Build Solution`)  
4. Run the application (`Debug → Start Debugging`)  

---

## Key Implementation Details

### MVVM

The application follows MVVM principles:

- **View**: XAML-only UI, no logic  
- **ViewModel**: state management, commands, property change notifications  
- **Model**: optional calculation logic (extendable)

### Commands

User interactions are handled through `RelayCommand`, enabling:

- decoupled UI  
- testable logic  
- no event handlers in code-behind  

### Data Binding

The `Display` property is bound to the UI using:

```xml
<TextBox Text="{Binding Display}" ... />
```
