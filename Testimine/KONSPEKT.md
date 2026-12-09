# Ühiktestid: Tooded_DB (xUnit + Moq)

Projekt: **Tooded_DB** (WinForms + EF Core 8). Testprojekt: **Tooded_DB.Tests** (xUnit).
Kokku **43 testi**, kõik rohelised.

---

## Osa 1. Testprojekti loomine

- Lahendusele lisati projekt **xUnit Test Project** nimega `Tooded_DB.Tests`.
- `TargetFramework` = `net8.0-windows`, `UseWindowsForms` = `true` (põhiprojekt on WinForms).
- NuGet paketid: `Moq`, `Microsoft.EntityFrameworkCore.Sqlite`.
- Projektiviide: `Tooded_DB.Tests` → `Tooded_DB`.

![Lahendus](01_osa1_lahendus.png)

Lahendus ehitub vigadeta:

![Ehitus](02_osa1_ehitus.png)

---

## Osa 2. Koodi ettevalmistamine testimiseks

Loogika tõsteti vormidest välja eraldi klassidesse, et seda saaks testida ilma akendeta.

| Muudatus | Fail |
|---|---|
| `ToodedContext(DbContextOptions<ToodedContext>)` konstruktor + `if (optionsBuilder.IsConfigured) return;` | `ToodedContext.cs` |
| Sisendi kontroll: `OnKorrektneNimi`, `LoeKogus`, `LoeHind` | `ToodeValidaator.cs` |
| Sisselogimine: `LogiSisse(kasutajanimi, parool)` | `KasutajaTeenus.cs` |
| Ostukorv: `Ridad`, `Kokku`, `Lisa`, `Tyhjenda` | `Ostukorv.cs` |
| Liides `IEmailSaatja` + päris saatja `GmailSaatja` | `IEmailSaatja.cs`, `GmailSaatja.cs` |
| Arve saatmine: `SaadaArve(saaja, pdfFail)` | `ArveTeenus.cs` |

Vormid (`LoginForm`, `Form2`, `KassaForm`) kasutavad nüüd neid klasse. Rakendus töötab nagu enne:

Vale parool:

![Vale parool](03_osa2_vale_parool.png)

Õige sisselogimine:

![Sisselogimine](04_osa2_sisselogimine.png)

Hinna kontroll toote lisamisel:

![Hinna kontroll](05_osa2_hinna_kontroll.png)

Ostukorv kassas:

![Ostukorv](06_osa2_ostukorv.png)

---

## Osa 3. Esimesed testid (Arrange – Act – Assert)

**OstukorvTests** (`[Collection("Ostukorv")]`, `IDisposable` tühjendab korvi):

| Test | Kontrollib |
|---|---|
| `Lisa_UusToode_LisabUheRea` | uus toode → 1 rida |
| `Lisa_SamaToodeKahesti_SuurendabKogust` | sama toode → kogus liidetakse |
| `Kokku_KaksToodet_LiidabRidadeSummad` | 2 × 1,20 + 1 × 2,35 = 4,75 |
| `Tyhjenda_TaisKorv_EemaldabKoikRead` | korv on tühi |
| `Summa_Rida_KorrutabHinnaKogusega` | 2,35 × 3 = 7,05 |

**PasswordHelperTests**:

| Test | Kontrollib |
|---|---|
| `Hash_Parool_EiSalvestaParooliEnnast` | räsi ≠ parool |
| `Verify_OigeParool_TagastabTrue` | õige parool sobib |
| `Verify_ValeParool_TagastabFalse` | vale parool ei sobi |
| `Hash_SamaParoolKahesti_AnnabErinevadRasid` | sool → erinevad räsid |

---

## Osa 4. Parameetritega testid (`[Theory]` + `[InlineData]`)

**ToodeValidaatorTests**:

| Test | Andmed |
|---|---|
| `LoeHind_KorrektneArv_Onnestub` | `"2,50"`, `"2.50"`, `"0"`, `" 10 "` |
| `LoeHind_ValeSisend_Ebaonnestub` | `"abc"`, `""`, `"-1"`, `null` |
| `LoeKogus_Arv_Onnestub` | `"0"`, `"5"`, `"1000"`, `"2,5"` |
| `LoeKogus_ValeSisend_Ebaonnestub` | `"-3"`, `"kolm"`, `""` |
| `OnKorrektneNimi_EriSisendid_AnnabOigeVastuse` | `"Piim"` → true; `""`, `" "`, `null` → false |

Kogus on selles projektis `decimal`, seepärast sobib ka `"2,5"`.

---

## Osa 5. Andmebaasi testid (SQLite in-memory)

**AndmebaasiTest** – baasklass: avab `SqliteConnection("DataSource=:memory:")`, loob `ToodedContext`-i ja kutsub `EnsureCreated()`. Iga test saab uue tühja andmebaasi.

**AndmebaasiTests**:

| Test | Kontrollib |
|---|---|
| `Toode_IlmaPildita_Salvestub` | `Pilt` võib olla `null` |
| `Toode_OlematuKategooria_AnnabVea` | välisvõti → `DbUpdateException` |
| `Kasutaja_SamaNimiKahesti_AnnabVea` | unikaalne `Kasutajanimi` → `DbUpdateException` |
| `Kategooria_Include_LaebKaTooted` | `Include(k => k.Tooded)` laeb tooted |

Algandmete testi ei ole: algandmed lisatakse `Program.cs`-is, mitte `HasData` kaudu, seega uus testibaas on tühi.

**KasutajaTeenusTests**:

| Test | Kontrollib |
|---|---|
| `LogiSisse_OigedAndmed_TagastabKasutaja` | õige nimi + parool → kasutaja |
| `LogiSisse_ValeParool_TagastabNull` | vale parool → `null` |
| `LogiSisse_TundmatuKasutaja_TagastabNull` | olematu kasutaja → `null` |
| `LogiSisse_SuuredTahedJaTuhikud_TootabKa` | `" TEST "` → leitakse |

---

## Osa 6. Mock-objektid (Moq)

**ArveTeenusTests**: `Mock<IEmailSaatja>` antakse `ArveTeenus`-ele, päris kirja ei saadeta. PDF-iks on ajutine fail `Path.GetTempFileName()`.

| Test | Moq |
|---|---|
| `SaadaArve_KorrektneAadress_SaadabKirjaUheKorra` | `Verify(..., Times.Once)` |
| `SaadaArve_KorrektneAadress_TyhjendabKorvi` | korv on pärast saatmist tühi |
| `SaadaArve_ValeAadress_EiSaadaKirja` (`""`, `"pole-aadress"`, `"ostja@"`) | `Times.Never` |
| `SaadaArve_PdfPuudub_EiSaadaKirja` | `VerifyNoOtherCalls()` |
| `SaadaArve_ServeriViga_KorvJaabAlles` | `Setup(...).Throws(new SmtpException(...))` |

---

## Osa 7. Testide käivitamine Visual Studios

**Test → Test Explorer → Run All Tests**: 43 testi, kõik rohelised.

![Kõik testid rohelised 1](07_osa7_koik_testid_rohelised_1.png)

![Kõik testid rohelised 2](08_osa7_koik_testid_rohelised_2.png)

**Punane test.** `KassaForm.cs` real `Brutto => Math.Round(Hind * Kogus, 2)` muudeti `*` → `+`. Kaks testi kukkusid läbi:

- `Kokku_KaksToodet_LiidabRidadeSummad` – Expected 4,75, Actual 6,55
- `Summa_Rida_KorrutabHinnaKogusega` – Expected 7,05, Actual 5,35

![Punane test](09_osa7_test_punane.png)

Pärast `*` tagasi panemist on jälle kõik 43 testi rohelised.
