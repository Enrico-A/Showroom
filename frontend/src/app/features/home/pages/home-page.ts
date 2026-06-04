import { Component, inject } from '@angular/core';

import { APP_SETTINGS } from '../../../core/tokens/app-settings.token';

@Component({
  selector: 'app-home-page',
  template: `
    <section class="grid gap-6 lg:grid-cols-[1.5fr_1fr]">
      <div class="space-y-4 rounded-[2rem] bg-white p-8 shadow-[0_24px_80px_-40px_rgba(0,0,0,0.35)]">
        <p class="text-sm font-medium uppercase tracking-[0.28em] text-[var(--color-accent)]">
          Technical setup
        </p>
        <h2 class="max-w-2xl text-4xl font-semibold tracking-tight text-balance">
          Frontend e backend sono predisposti per un sito showroom multimarca.
        </h2>
        <p class="max-w-2xl text-base leading-7 text-black/70">
          Questa baseline iniziale prepara struttura Angular, configurazione API e shell
          applicativa senza introdurre ancora le funzionalita del catalogo.
        </p>
      </div>

      <aside class="rounded-[2rem] border border-black/8 bg-[var(--color-panel)] p-8">
        <p class="text-sm font-medium uppercase tracking-[0.24em] text-black/50">
          API base URL
        </p>
        <code class="mt-3 block rounded-2xl bg-black px-4 py-3 text-sm text-white">
          {{ appSettings.apiBaseUrl }}
        </code>
        <p class="mt-4 text-sm leading-6 text-black/65">
          Il routing frontend e la configurazione HTTP sono ora centralizzati in core/.
        </p>
      </aside>
    </section>
  `
})
export class HomePage {
  protected readonly appSettings = inject(APP_SETTINGS);
}
