import { Component } from '@angular/core';
import { RouterOutlet } from '@angular/router';

@Component({
  selector: 'app-shell',
  imports: [RouterOutlet],
  template: `
    <div class="min-h-screen bg-[var(--color-surface)] text-[var(--color-ink)]">
      <header class="border-b border-black/5 bg-white/80 backdrop-blur">
        <div class="mx-auto flex max-w-6xl items-center justify-between px-6 py-4">
          <div>
            <p class="text-xs font-semibold uppercase tracking-[0.32em] text-[var(--color-accent)]">
              Showroom
            </p>
            <h1 class="text-lg font-semibold text-[var(--color-ink)]">
              Base tecnica pronta per lo sviluppo
            </h1>
          </div>
          <span class="rounded-full border border-black/10 px-3 py-1 text-xs text-black/60">
            Angular 21 + Tailwind CSS
          </span>
        </div>
      </header>

      <main class="mx-auto max-w-6xl px-6 py-10">
        <router-outlet />
      </main>
    </div>
  `
})
export class AppShellComponent {}
