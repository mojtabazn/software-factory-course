# Seat map

## Goal

A visitor wants to see where there are free seats, before choosing.

## Behaviour

A click on a show opens a page with the movie, day, time and auditorium, and a map of all seats. The screen is at the top. Every seat shows its name, for example `C7`, and if it is free or taken.

## Rules

- The map follows the rows and seats of the auditorium, see `docs/PRODUCT.md`.
- Standard and premium seats look different. A legend explains the kinds and their prices.
- Taken means: the seat is part of a booking for this show. A booking in this requirement is only the table, plus demo data.
- The rule "a seat can be booked once per show" is in the database from the start, see `docs/DATA.md`.

## Special cases

- The show has started: "This show has started. You can no longer book it." with a link to the movie. No map.
- All seats are taken: the map is still shown, with the text "This show is sold out."
- An unknown show: "We cannot find this show." The answer of the server is 404.

## How we see that it works

- A show in Red has 80 seats: A1 to H10. Rows G and H are premium.
- A show in Blue has 40 seats: A1 to E8. Rows D and E are premium.
- One demo show has C4 and C5 taken. The same seats are free in another show in the same auditorium.

## Out of scope

Choosing seats and making a booking.
