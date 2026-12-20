import { Component } from '@angular/core';
import { CHANGELOG, formatDate } from './changelog';

/** Startseite: Hinweis „Early Access“ und Changelog, neueste Einträge zuerst. */
@Component({
  selector: 'app-home',
  templateUrl: './home.html',
})
export class Home {
  protected readonly changelog = CHANGELOG;
  protected readonly formatDate = formatDate;
}
