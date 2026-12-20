import { Component } from '@angular/core';
import { RouterLink } from '@angular/router';

/** Platzhalter für die Detailseite einer Veranstaltung. Inhalt kommt mit S14. */
@Component({
  selector: 'app-lan-party-details',
  imports: [RouterLink],
  template: `
    <h1 class="h3">Veranstaltung</h1>
    <p>Die Details kommen bald.</p>
    <a routerLink="/veranstaltungen">Zurück zu den Veranstaltungen</a>
  `,
})
export class LanPartyDetails {}
