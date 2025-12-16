# MyMiniTNB - .NET MAUI Utility Billing App

A modern cross-platform mobile application built with **.NET 9** and **.NET MAUI**, demonstrating enterprise-grade architecture with JWT authentication, service layers, and clean separation of concerns.

## ?? Features

### ? Authentication & Authorization
- **Secure Login System** with credentials validation
- **JWT Token Management** - Mock JWT implementation (ready for real API)
- **Secure Storage** - Uses `Microsoft.Maui.Storage.SecureStorage` for sensitive data
- **Auto-Routing** - Automatically routes to Login or Home based on authentication state
- **Logout** - Clear token and return to login

### ? Bills Management
- **Bills Dashboard** - View summary of utility bills
- **Bill Listing** - Display bills in an organized CollectionView with:
  - Account number
  - Bill amount (RM currency format)
  - Due date
  - Payment status (Paid/Unpaid/Overdue)
- **Bill Details** - Tap any bill to view full details
- **Refresh Capability** - Reload bills data

### ? Navigation & Routing
- **Shell Navigation** - Multi-tab interface with:
  - Bills (Home)
  - Usage
  - Support
  - Profile
- **Query Parameter Routing** - Navigate between pages with data
- **Deep Linking Ready**

### ? Architecture & Design Patterns

#### MVVM Pattern
- **ViewModels** - `HomeViewModel` with `ObservableCollection` and Commands
- **Data Binding** - Compiled bindings with `x:DataType` for performance
- **Commands** - `RefreshCommand` and `OpenBillCommand` for user interactions

#### Service Layer Architecture
```
UI (Pages) 
  ?
ViewModels 
  ?
Services (IAuthService, IBillingService, IApiClient)
  ?
Models (Data contracts)
```

#### Dependency Injection
- Configured in `MauiProgram.cs`
- Singleton services: `IAuthService`, `IApiClient`, `AppShell`
- Transient pages: Automatically instantiated with required dependencies
- Constructor injection throughout

## ?? Project Structure

```
MyMiniTnb/
??? Models/
?   ??? ApiResult.cs              # Generic API response wrapper
?   ??? BillSummary.cs            # Bill data model
?   ??? LoginRequest.cs           # Login API contract
?   ??? LoginResponse.cs          # Login response with token
??? Services/
?   ??? IAuthService.cs           # Auth interface
?   ??? AuthService.cs            # JWT token management
?   ??? IApiClient.cs             # HTTP client interface
?   ??? ApiClient.cs              # Reusable HTTP with Bearer token
?   ??? IBillingService.cs        # Billing operations interface
?   ??? MockBillingService.cs     # Mock data (3 sample bills)
??? ViewModels/
?   ??? HomeViewModel.cs          # MVVM ViewModel for Bills
??? Pages/
?   ??? LoginPage.xaml(.cs)       # Authentication UI
?   ??? HomePage.xaml(.cs)        # Bills dashboard
?   ??? BillDetailsPage.xaml(.cs) # Bill details view
?   ??? ProfilePage.xaml(.cs)     # User profile & logout
?   ??? UsagePage.xaml(.cs)       # Usage tracking
?   ??? SupportPage.xaml(.cs)     # Support & help
??? App.xaml(.cs)                 # Application root
??? AppShell.xaml(.cs)            # Shell navigation definition
??? MauiProgram.cs                # DI & startup configuration
??? GlobalXmlns.cs                # Global XML namespace definitions
```

## ?? Getting Started

### Prerequisites
- **.NET 9 SDK** or later
- **Visual Studio 2022** with MAUI workload
- Or **Visual Studio Code** with C# DevKit

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/MyMiniTnb.git
   cd MyMiniTnb
   ```

2. **Restore dependencies**
   ```bash
   dotnet restore
   ```

3. **Run on Windows**
   ```bash
   dotnet run --framework net9.0-windows10.0.19041.0
   ```

### Demo Credentials
- **Email:** `demo@user.com`
- **Password:** `1234`

## ?? Test Workflow

1. **Launch App** ? Shows Login page (no stored token)
2. **Login** ? Enter demo credentials ? Routes to Bills tab
3. **View Bills** ? See 3 sample bills with details
4. **Click "View Details"** ? Opens detailed bill page
5. **Click "Refresh"** ? Reloads bills from service
6. **Navigate Tabs** ? Switch between Bills, Usage, Support, Profile
7. **Logout** ? Click "Logout" in Profile tab ? Clears token ? Returns to Login
8. **Close & Reopen** ? App auto-routes to Home (token persists)

## ?? Authentication Flow

```
Login Page
  ?
AuthService.LoginAsync(LoginRequest)
  ??? Validate credentials
  ??? Generate fake JWT token
  ??? Store in SecureStorage
  ??? Return ApiResult<LoginResponse>
  ?
Auto-Route to Home
  ?
App Running
  ??? IApiClient auto-attaches Bearer token
  ??? Token included in all requests
  ??? (Ready for real API calls)
  ?
Logout
  ??? Clear SecureStorage
  ??? Route to Login
```

## ??? Architecture Highlights

### Service Abstraction
- **IAuthService** - Token management & authentication
- **IBillingService** - Bill data operations
- **IApiClient** - HTTP operations with automatic Bearer token attachment

### Data Flow
```
MockBillingService (Mock Data)
  ?
HomeViewModel (ObservableCollection<BillSummary>)
  ?
HomePage (CollectionView binding)
  ?
BillDetailsPage (Query parameter routing)
```

### API Client Readiness
The `ApiClient` is production-ready:
- ? Automatic Bearer token attachment
- ? Supports GET and POST with JSON
- ? Configurable base address (currently dummy)
- ? 30-second timeout
- ? Ready to swap `MockBillingService` for real API

### Next Steps for Production
1. Replace `MockBillingService.GetBillsAsync()` with real API call via `IApiClient`
2. Update `ApiClient` base address to real API endpoint
3. Implement error handling & retry logic
4. Add loading indicators during API calls
5. Implement token refresh logic
6. Add more pages (Usage, Support with real data)

## ??? Technologies & Libraries

| Technology | Version | Purpose |
|-----------|---------|---------|
| .NET | 9.0 | Framework |
| MAUI | Latest | Cross-platform UI |
| C# | 13.0 | Language |
| Microsoft.Maui.Storage | Latest | Secure token storage |
| Microsoft.Extensions.Http | 9.0.0 | HttpClient factory |
| Microsoft.Extensions.DependencyInjection | Latest | DI container |

## ?? Supported Platforms

- ? **Windows** (net9.0-windows10.0.19041.0)
- ? **Android** (net9.0-android) - Ready to build
- ? **iOS** (net9.0-ios) - Ready to build
- ? **macOS** (net9.0-maccatalyst) - Ready to build

## ?? UI/UX Features

- **Modern Material Design** - MAUI default styling
- **Responsive Layout** - Adapts to different screen sizes
- **Data Binding** - Compiled bindings for performance
- **CollectionView** - Efficient list rendering with data templates
- **Frame Containers** - Professional card-based bill display
- **Color-coded Status** - Red error labels for user feedback

## ?? Learning Value

This project demonstrates:
- ? **Clean Architecture** - Separation of concerns
- ? **MVVM Pattern** - Proper view model implementation
- ? **Dependency Injection** - Professional DI setup
- ? **Service Layer** - Abstraction from UI
- ? **API Integration** - Ready for real backends
- ? **Security** - JWT token management
- ? **Data Binding** - MAUI binding best practices
- ? **Navigation** - Shell routing & query parameters
- ? **Error Handling** - Result pattern with ApiResult<T>

## ?? Future Enhancements

- [ ] Real API integration
- [ ] Token refresh mechanism
- [ ] Biometric authentication
- [ ] Offline data caching
- [ ] Payment integration
- [ ] Bill payment history
- [ ] Usage analytics dashboard
- [ ] Push notifications
- [ ] Dark theme support
- [ ] Multi-language support

## ?? License

This project is open source and available under the MIT License.

## ?? Author

**Your Name** - Portfolio Project
- GitHub: [@yourusername](https://github.com/yourusername)
- Email: your.email@example.com

---

**Built with ?? using .NET 9 and MAUI**
