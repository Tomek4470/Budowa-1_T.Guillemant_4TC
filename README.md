# Minutnik

Aplikacja Avalonia: 25 min pracy, 5 min przerwy, licznik i historia cykli.

## Pomiary

Agent: VS Code (Copilot)   Model: AUTO

| Co | Wartość | Narzędzie / źródło | Data |
|----|---------|--------------------|------|
| Tokeny pierwszej wiadomości (PL) | ___ | Tokenizer Playground, tokenizer: ___ | 2026-12-08 |
| Tokeny pierwszej wiadomości (EN) | ___ | Tokenizer Playground, tokenizer: ___ | 2026-12-08 |
| Okno kontekstu | Tryb AUTO dobiera model automatycznie (brak jednego stałego limitu) | VS Code Copilot (tryb AUTO) | 2026-12-08 |
| Maks. długość odpowiedzi | Tryb AUTO dobiera model automatycznie (brak jednego stałego limitu) | VS Code Copilot (tryb AUTO) | 2026-12-08 |

## Próba: przecinek i kropka

| Wpisane w pole długości | Co się stało |
|-------------------------|--------------|
| `25,5` | ___ |
| `25.5` | Wpisana wartość w polu zaokrągliła się do `26`, ale minutnik nadal odliczał od `25` (nie zaktualizował odliczania do `26`). |

Data próby: 2026-12-08