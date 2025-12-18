# Upgrade na .NET 10

Tento dokument obsahuje analýzu projektu a plán upgradu z .NET 9 na .NET 10.

## Současný stav projektu

### Projekt: Demo.csproj
- **Aktuální framework:** `net9.0`
- **Typ projektu:** ASP.NET Core Web Application (Blazor Server)
- **Nullable reference types:** Vypnuto
- **Implicit usings:** Zapnuto

### Závislosti NuGet balíčků

| Balíček | Aktuální verze | Verze pro .NET 10 |
|---------|----------------|-------------------|
| Azure.AI.OpenAI | 2.1.0 | ⚠️ Zkontrolovat kompatibilitu |
| Microsoft.EntityFrameworkCore.Sqlite | 9.0.0 | 10.0.0 |

## Plán upgradu

### 1. Aktualizace target frameworku

**Soubor:** `src/Demo.csproj`

```xml
<TargetFramework>net10.0</TargetFramework>
```

### 2. Aktualizace NuGet balíčků

#### Entity Framework Core
```xml
<PackageReference Include="Microsoft.EntityFrameworkCore.Sqlite" Version="10.0.0" />
```

#### Azure.AI.OpenAI
- Zkontrolovat dostupnost verze kompatibilní s .NET 10
- Postupovat podle dokumentace od Microsoft/Azure týmu
- Pravděpodobně bude potřeba upgrade na novější verzi

### 3. Kontrola breaking changes

#### ASP.NET Core 10
- Zkontrolovat [oficiální dokumentaci breaking changes](https://learn.microsoft.com/en-us/dotnet/core/compatibility/aspnet-core/10.0/overview)
- Zejména se zaměřit na:
  - Změny v middleware pipeline
  - Static files a static assets handling
  - Blazor komponenty a rendering

#### Entity Framework Core 10
- Zkontrolovat změny v API pro DbContext
- Ověřit kompatibilitu SQLite provideru
- Případné změny v LINQ dotazech

#### C# 13/14
- Projekt již využívá C# 13 features (file-scoped namespaces, primary constructors)
- Zkontrolovat nové jazykové funkce v C# 14

### 4. Oblasti vyžadující testování

#### DbContext a EF Core
**Soubory:**
- `src/Data/AppDbContext.cs`
- `src/Data/DbInit.cs`
- `src/Demo02_NextEditSuggestions/ProductService.cs`
- `src/Demo04_AgentMode/Subscriptions/SubscriptionService.cs`

**Akce:**
- Ověřit funkčnost `UseSqlite` s novou verzí
- Otestovat všechny LINQ dotazy
- Zkontrolovat migrační skripty (pokud existují)

#### ASP.NET Core middleware
**Soubor:** `src/Program.cs`

**Akce:**
- Ověřit `UseHttpsRedirection()`
- Zkontrolovat `MapStaticAssets()` - tato metoda může být ovlivněna změnami v .NET 10
- Otestovat vlastní extensions (`AddBrokenService()`, `AddApis()`)

#### Endpoints a Minimal API
**Soubory:**
- `src/Demo04_AgentMode/Endpoint.cs`
- `src/Demo05_VisualStudio2026/Endpoint.cs`
- `src/Demo04_AgentMode/Products/ProductsEndpoint.cs`
- `src/Demo04_AgentMode/Subscriptions/SubscriptionsEndpoint.cs`

**Akce:**
- Otestovat všechny API endpointy
- Ověřit správnou deserializaci/serializaci JSON
- Zkontrolovat routing a parameter binding

#### Služby a DI
**Soubory:**
- `src/Demo05_VisualStudio2026/BrokenService.cs` (obsahuje záměrnou chybu)
- `src/Demo02_NextEditSuggestions/ProductService.cs`
- `src/Demo03_CopilotChat/DummyProductService.cs`
- `src/Demo04_AgentMode/Subscriptions/SubscriptionService.cs`

**Akce:**
- Ověřit správné řešení DI (scoped/singleton/transient services)
- Otestovat ILogger funcionalitu

### 5. Postup upgradu

#### Krok 1: Příprava
```bash
# Záloha projektu
git checkout -b upgrade-net10

# Zkontrolovat dostupnost .NET 10 SDK
dotnet --list-sdks
```

#### Krok 2: Aktualizace projektu
1. Změnit `TargetFramework` v `Demo.csproj` na `net10.0`
2. Aktualizovat NuGet balíčky
3. Rebuild projektu

```bash
dotnet clean
dotnet restore
dotnet build
```

#### Krok 3: Testování
1. Spustit aplikaci lokálně
2. Otestovat všechny endpointy
3. Ověřit funkčnost databázových operací
4. Spustit unit testy (pokud existují)

#### Krok 4: Řešení problémů
- Sledovat kompilační chyby a varování
- Konzultovat breaking changes dokumentaci
- Případně aktualizovat kód podle nových best practices

### 6. Rizika a potenciální problémy

#### Vysoké riziko
- **Azure.AI.OpenAI** - může vyžadovat významnou změnu API nebo není ještě dostupná verze pro .NET 10
- **MapStaticAssets()** - nová metoda v .NET 9, může být změněna v .NET 10

#### Střední riziko
- **Entity Framework Core** - obvykle smooth upgrade, ale kontrola je nutná
- **BrokenService** - obsahuje záměrnou chybu, která může způsobit runtime problémy

#### Nízké riziko
- **Minimal APIs** - obvykle stabilní mezi verzemi
- **Dependency Injection** - základní funkcionalita zůstává zachována

### 7. Doporučení

1. **Před upgradem:**
   - Připravit kompletní sadu testů
   - Zdokumentovat všechny endpointy a jejich očekávané chování
   - Vytvořit zálohu databáze

2. **Během upgradu:**
   - Postupovat postupně po jednotlivých komponentách
   - Testovat každou změnu samostatně
   - Sledovat výkonnost aplikace

3. **Po upgradu:**
   - Provést thorough testing všech funkcionalit
   - Zkontrolovat logy na neočekávané warnings
   - Monitorovat produkční prostředí po nasazení

## Dodatečné poznámky

- Projekt používá file-scoped namespaces a primary constructors - moderní C# features
- Nullable reference types jsou vypnuty - zvážit zapnutí při upgradu
- Demo obsahuje záměrné chyby pro účely školení - tyto ponechat beze změny

## Odkazy

- [.NET 10 Release Notes](https://github.com/dotnet/core/tree/main/release-notes/10.0)
- [ASP.NET Core 10.0 Breaking Changes](https://learn.microsoft.com/en-us/dotnet/core/compatibility/aspnet-core/10.0/overview)
- [EF Core 10.0 What's New](https://learn.microsoft.com/en-us/ef/core/what-is-new/ef-core-10.0/whatsnew)
- [C# 14 Language Features](https://learn.microsoft.com/en-us/dotnet/csharp/whats-new/csharp-14)
