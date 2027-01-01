# List movies

## Goal

A visitor opens the website and sees which movies the cinema has.

## Behaviour

The home page shows every movie with title, duration, age rating and the first part of the description. Movies are sorted by title.

## Rules

- A movie has: title (1 to 100 characters), description (up to 1000), duration in minutes (1 to 400), age rating (one of All, 6, 9, 12, 16, 18).
- A description longer than 120 characters is cut after the last whole word that fits, followed by `…`.
- This is the first requirement. It also creates the database with its first table, the demo movies, and the look from `docs/UI.md`.
- Remove the empty example tests of the project templates.

## Special cases

- No movies: the page says "There are no movies at the moment. Please come back soon."

## How we see that it works

- The demo data has five movies. The home page shows five, sorted by title.
- A movie of 105 minutes shows `1 h 45 min`. One of 60 minutes shows `1 h`. One of 45 minutes shows `45 min`.

## Out of scope

Posters, search, show times, and a page for one movie.
