# Movie details

## Goal

A visitor wants to read everything about one movie before choosing it.

## Behaviour

A click on a movie on the home page opens its own page with the title, duration, age rating and the complete description.

## Rules

- The address is `/movies/<id>`, so a visitor can send the link to a friend.
- The page has a link back to all movies.

## Special cases

- An unknown movie: the page says "We cannot find this movie." with a link to all movies. The answer of the server is 404.

## How we see that it works

- Open a movie with a long description. The home page shows a cut text, this page shows all of it.
- Open `/movies/99999`. The message appears.

## Out of scope

Show times, trailers and ratings by visitors.
