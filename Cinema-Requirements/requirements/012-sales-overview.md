# Sales overview

## Goal

Staff see how well the shows sell.

## Behaviour

Under `/staff/sales` staff choose a first and a last day and see a table with one line per show: day, time, movie, auditorium, seats booked, seats in total, and the booked amount. The last line has the totals.

## Rules

- The first view shows today and the next six days.
- The amount uses the price stored in the booking.
- Cancelled bookings do not count.
- The day is the day the show starts. Both chosen days are included.
- At most 92 days at once.
- The page shows no names and no e-mail addresses.

## Special cases

- No shows in this period: "No shows between <day> and <day>."
- The last day is before the first: "The last day must be on or after the first day."

## How we see that it works

- One show in Red with a booking for F1 and G1, and a cancelled booking for A1: `2 of 80` and `€27.00`.
- A show without bookings is listed with `0` and `€0.00`.

## Out of scope

Charts, downloads, and money that was really paid at the counter.
