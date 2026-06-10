using Klokken;

Klok basis = new Klok(9, 5);
basis.ToonTijd();

Digitale24UursKlok digitaal = new Digitale24UursKlok(9, 5);
digitaal.ToonTijd();

AmerikaanseKlok amerikaans = new AmerikaanseKlok(14, 30);
amerikaans.ToonTijd();

AmerikaanseKlok middernacht = new AmerikaanseKlok(0, 0);
middernacht.ToonTijd();

AmerikaanseKlok middag = new AmerikaanseKlok(12, 0);
middag.ToonTijd();