import { Component } from '@angular/core';
import { formatDate } from '../../core/dates/format-date';
import { CHANGELOG } from './changelog';

/** Startseite: Hinweis „Early Access“ und Changelog, neueste Einträge zuerst. */
@Component({
  selector: 'app-home',
  templateUrl: './home.html',
})
export class Home {
  protected readonly changelog = CHANGELOG;
  protected readonly formatDate = formatDate;
}
