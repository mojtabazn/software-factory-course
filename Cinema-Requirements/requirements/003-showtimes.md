# Show times

## Goal

A visitor wants to know when a movie can be seen.

## Behaviour

The page of a movie lists its coming shows, grouped by day. Each show has a start time and the name of the auditorium.

## Rules

- A show has a movie, an auditorium and a start time.
- Only shows that have not started yet, for today and the next six days.
- Days and times are sorted from early to late.
- This requirement creates the two auditoriums from `docs/PRODUCT.md`, and demo shows.
- Demo shows are planned from the day the app starts with an empty database. Shows in one auditorium do not overlap.

## Special cases

- No coming shows: "No shows in the next seven days."
- A show that starts exactly now has started.

## How we see that it works

Fixed clock on Friday 14 March 2025, 19:30:

- A show at 19:30 today is not listed. A show at 19:31 is.
- A show on Thursday 20 March at 23:00 is listed. A show on Friday 21 March is not.

## Out of scope

Seats, booking, and a page with the shows of all movies.
