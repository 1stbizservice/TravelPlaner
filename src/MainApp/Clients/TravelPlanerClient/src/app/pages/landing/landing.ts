import { Component, OnDestroy, signal, WritableSignal } from '@angular/core';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import {NgOptimizedImage} from "@angular/common";
import {RouterLink} from "@angular/router";

interface Feature { icon: string; title: string; desc: string; images: string[]; index: WritableSignal<number>; }

@Component({
  selector: 'clapp-landing',
    imports: [MatToolbarModule, MatButtonModule, MatCardModule, MatIconModule, MatChipsModule, NgOptimizedImage, RouterLink],
  templateUrl: './landing.html',
  styleUrl: './landing.css',
})
export class Landing implements OnDestroy {
  heroSlides = [
    { img: 'assets/mockups/planning-1.svg', label: 'Plan together on one board' },
    { img: 'assets/mockups/schedule-1.svg', label: 'One shared schedule' },
    { img: 'assets/mockups/expenses-1.svg', label: 'Split every expense' },
    { img: 'assets/mockups/photos-1.svg', label: 'All trip photos, shared' },
  ];
  heroIndex = signal(0);
  private heroTimer = setInterval(() => this.heroIndex.update(i => (i + 1) % this.heroSlides.length), 3500);

  features: Feature[] = [
    { icon: 'explore', title: 'Plan together', desc: 'Drop ideas into a shared board, vote, and watch the itinerary build itself.',
      images: ['assets/mockups/planning-1.svg', 'assets/mockups/planning-2.svg', 'assets/mockups/planning-3.svg'], index: signal(0) },
    { icon: 'calendar_month', title: 'One shared timeline', desc: 'Flights, hotels, and tickets — all in one synced schedule.',
      images: ['assets/mockups/schedule-1.svg', 'assets/mockups/schedule-2.svg', 'assets/mockups/schedule-3.svg'], index: signal(0) },
    { icon: 'account_balance_wallet', title: 'Split expenses', desc: 'Track who paid for what and settle up automatically.',
      images: ['assets/mockups/expenses-1.svg', 'assets/mockups/expenses-2.svg', 'assets/mockups/expenses-3.svg'], index: signal(0) },
    { icon: 'photo_camera', title: 'Memories in one place', desc: 'Every trip photo, organized by day, shared with the group.',
      images: ['assets/mockups/photos-1.svg', 'assets/mockups/photos-2.svg', 'assets/mockups/photos-3.svg'], index: signal(0) },
  ];

  reviews = [
    { name: 'Priya S.', quote: 'Finally a group trip clapp that keeps the chaos out of group chats.' },
    { name: 'Marcus T.', quote: 'Splitting costs after the trip used to take an hour. Now it\u2019s instant.' },
    { name: 'Elena R.', quote: 'The timeline view alone is worth it — nobody misses a flight anymore.' },
  ];

  goHero(i: number) { this.heroIndex.set(i); }
  step(f: Feature, d: number) { f.index.update(i => (i + d + f.images.length) % f.images.length); }
  ngOnDestroy() { clearInterval(this.heroTimer); }
}
