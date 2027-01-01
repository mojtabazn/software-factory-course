# Data

SQLite, in the file `cinema.db` in the folder of `Cinema.Web`. The connection string is in `appsettings.json` and is called `Cinema`.

## Rules because of SQLite

- **Money** is a whole number of cents (`int`, name ends with `Cents`). SQLite has no real decimal type.
- **Time of a show** is a `DateTime` in the local time of the cinema. No `DateTimeOffset`: SQLite cannot sort it.
- **One writer at a time.** Keep transactions short, and never wait for a visitor inside one.
- **Text search** with `LIKE` ignores upper and lower case only for English letters. That is enough here.

## Rules for every table

- The database protects what must never happen: use keys, `NOT NULL` and unique indexes, not only code.
- **A seat can be booked once per show.** A unique index on show and seat guarantees it. The code handles the error of that index as "seat is taken".
- Only store personal data we need: the name and e-mail address on a booking.

## Migrations

- Change the schema only with a migration, in the same pull request as the code.
- At start-up the app applies open migrations.
- Never change a migration that is on `main`. Add a new one.

## Demo data

In the environment `Development`, an empty database gets demo data: the two auditoriums, five movies, and shows for the next seven days. Demo data uses invented movies and no real people. In other environments only the two auditoriums are created.

Each requirement adds only the demo data it needs.
