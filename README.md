# 🏡 Školení GitHub Copilot - Demo Aplikace

Tato aplikace slouží jako demonstrační projekt pro školení GitHub Copilot. Jedná se o **ASP.NET Core 9.0 Web API** aplikaci s ukázkami různých technik a možností použití GitHub Copilot při vývoji.

## 📋 O aplikaci

Demo aplikace je postavena na **ASP.NET Core 9.0** s využitím **Minimal APIs** pro definici REST API endpointů. Aplikace používá **Entity Framework Core** s **SQLite** databází pro persistenci dat a obsahuje několik demonstračních modulů zaměřených na různé aspekty vývoje s GitHub Copilot.

### Technologie
- **.NET 9.0**
- **ASP.NET Core Web API**
- **Entity Framework Core** s SQLite databází
- **Minimal APIs**
- **Azure OpenAI** integrace

## 🎯 Funkcionality

Aplikace je rozdělena do několika demonstračních modulů:

### Demo01 - Completions
Ukázky základních dokončování kódu (code completions) s GitHub Copilot.

### Demo02 - Next Edit Suggestions
Demonstrace návrhů následujících úprav kódu pomocí služby `ProductService` pro práci s produkty.

### Demo03 - Copilot Chat
Ukázky použití Copilot Chat s pomocnými službami jako `DummyProductService` a `RandomHelper`.

### Demo04 - Agent Mode
Plnohodnotné REST API endpointy implementované pomocí Minimal APIs:

#### **Products API** (`/products`)
- `GET /products?category={category}` - Získání seznamu produktů podle kategorie
  - Parametr: `category` (string) - filtr podle kategorie produktu
  - Response: Seznam produktů v dané kategorii

#### **Subscriptions API** (`/subscriptions`)
- `GET /subscriptions?plan={plan}` - Získání seznamu předplatných podle plánu
  - Parametr: `plan` (string) - filtr podle typu předplatného
  - Response: Seznam předplatných podle plánu

### Demo05 - Visual Studio 2026
Ukázky pro Visual Studio 2026 včetně debugovacích endpointů:
- `GET /broken` - Endpoint pro testování BrokenService
- `GET /vs2026` - Demo endpoint s ukázkovým kódem

### Datový model
Aplikace pracuje s následujícími entitami v SQLite databázi:
- **Products** - Produkty
- **Users** - Uživatelé
- **Emails** - E-mailové zprávy
- **Subscriptions** - Předplatná

## 🚀 Spuštění aplikace

### Prerekvizity
- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) nebo novější

### Postup spuštění

1. **Klonování repozitáře**
```bash
git clone https://github.com/rhlavaceksgs/skoleni-copilot.git
cd skoleni-copilot
```

2. **Přechod do složky projektu**
```bash
cd src
```

3. **Spuštění aplikace**
```bash
dotnet run
```

Aplikace bude dostupná na:
- **HTTPS:** `https://localhost:5001`
- **HTTP:** `http://localhost:5000`

4. **Alternativně - Build a spuštění**
```bash
dotnet build
dotnet run --project Demo.csproj
```

### Databáze
Aplikace automaticky vytvoří SQLite databázi `demo.db` při prvním spuštění. Inicializace databáze probíhá pomocí `DbInit` hosted service.

### Konfigurace
Nastavení aplikace se nachází v souboru `appsettings.json`:
- Logging úrovně
- Azure OpenAI endpoint (pro demo s GPT)
- API klíče (uloženy v user secrets)

Pro nastavení user secrets:
```bash
dotnet user-secrets set "GptApiKey" "your-api-key-here"
```

## 📚 Další informace

**Všechny ukázky a materiály jsou nově v [Notion](https://www.notion.so/miroslavholec/kolen-GPT-27e360b4e71080baacc5eb9f41208ffc?source=copy_link)** (veřejně nedostupné)

## 📄 Licence

Projekt je licencován pod MIT licencí - viz soubor [LICENSE](LICENSE).
