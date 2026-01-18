# Webová aplikace pro sjednávání schůzek

Webová aplikace vytvořená v **ASP.NET Core Blazor Server**, která umožňuje sjednávání schůzek pomocí sdíleného odkazu.

---

## Funkcionalita

- Přihlášení a registrace uživatelů pomocí **ASP.NET Identity**
- Podpora přihlášení pomocí **Google účtu (OAuth 2.0)**
- Přihlášený uživatel může:
  - vygenerovat **unikátní jednorázový odkaz** pro sjednání schůzky
  - zobrazit svůj osobní kalendář
- Odkaz lze použít **pouze jednou**

---
## Authentication (Google OAuth)

The project supports authentication via Google OAuth.

For security reasons, OAuth credentials are NOT stored in the repository.
To enable Google login locally, configure the following settings using
environment variables or .NET User Secrets:

Authentication:Google:ClientId  
Authentication:Google:ClientSecret  

Without these credentials, the application will still run,
but Google authentication will be disabled.


## Sjednání schůzky

- Přístupné přihlášeným i nepřihlášeným uživatelům (kromě vlastníka odkazu)
- Zobrazení:
  - jméno a iniciála příjmení vlastníka
  - počet schůzek v aktuálním měsíci
  - měsíční kalendář

### Pravidla sjednávání schůzek
- Nelze sjednat schůzku:
  - v minulosti nebo v aktuální den
  - o víkendech
  - během státních svátků České republiky
  - více než **2 měsíce dopředu**
- Schůzky jsou možné v čase **9:00–16:00**
- Minimální pauza mezi schůzkami je **15 minut**
- Maximálně **3 schůzky za den**
- Jedním odkazem lze sjednat pouze **jednu schůzku**

---

## Modal pro výběr schůzky

- Výběr délky schůzky (30 / 45 / 60 minut)
- Dynamicky generované časové sloty
- Neplatné nebo obsazené termíny jsou deaktivované
- Zadání jména a příjmení návštěvníka

---

## Kalendář uživatele

- Přístupný pouze přihlášenému uživateli
- Měsíční přehled schůzek
- Zvýraznění dnů s obsazenými termíny
- Možnost **zrušit schůzku**

---

## Použité technologie

- ASP.NET Core Blazor Server
- Entity Framework Core
- ASP.NET Identity
- Google OAuth 2.0
- SQL Server
- Tailwind CSS

---

## Využití AI

AI nástroje byly využity **minimálně**:
- pro konzultaci architektury aplikace
- pro vysvětlení některých částí Blazor syntaxe
- pro drobné úpravy UI a formulace textů

Veškerá aplikační logika, struktura projektu a implementace funkcionality byly vytvořeny **manuálně autorkou projektu**.

---

