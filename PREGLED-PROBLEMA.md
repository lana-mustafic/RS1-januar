# Pregled projekta — šta nije dobro i šta popraviti

Fokus: frontend modul **Dostavljači** (tu app trenutno ne kompajlira). Backend za dostavljače je uglavnom u redu. Ostali moduli (products, orders, auth) nisu dio ovih grešaka.

---

## Prioritet 0 — greške zbog kojih build pada

Ove tri greške moraju nestati prije bilo čega drugog.

### 1. `dostavljaci-add.component.html` — SCSS umjesto HTML-a

**Greške:**

- `NG5002: Invalid ICU message. Missing '}'` (linija ~34, `.header-card {`)
- `NG5002: Unexpected character "EOF"` (kraj fajla)

**Uzrok:** U `dostavljaci-add.component.html` je zalijepljen **SCSS** (`$primary-color`, `.header-card {`, `&:hover`, `::ng-deep`…). Angular template parser vidi `{` i misli da je ICU / interpolacija.

Istovremeno je `dostavljaci-add.component.scss` **prazan**. Stilovi su u HTML fajlu.

**Šta uraditi:**

1. Sav sadržaj iz `dostavljaci-add.component.html` prebaci u `dostavljaci-add.component.scss`.
2. U `.html` stavi pravi Angular template (isti raspored kao edit / products-add).

Predloženi HTML (naslov i dugme za add, ne edit):

```html
<div class="container">
  <div class="header-card mat-elevation-z2">
    <h1>Novi dostavljač</h1>
  </div>

  <div class="form-card">
    <form [formGroup]="form" (ngSubmit)="onSubmit()">
      <div *ngIf="errorMessage" class="error-banner">
        <mat-icon>error</mat-icon>
        <span>{{ errorMessage }}</span>
      </div>

      <div *ngIf="isLoading" class="loading-overlay">
        <mat-spinner diameter="50"></mat-spinner>
        <p>Spremanje...</p>
      </div>

      <mat-form-field appearance="outline" class="full-width">
        <mat-label>NAZIV</mat-label>
        <input matInput formControlName="naziv" placeholder="Unesite naziv" />
        <mat-error *ngIf="hasError('naziv')">
          {{ getErrorMessage('naziv') }}
        </mat-error>
      </mat-form-field>

      <mat-form-field appearance="outline" class="full-width">
        <mat-label>KOD</mat-label>
        <input matInput formControlName="kod" placeholder="Maksimalno 3 karaktera" maxlength="3" />
        <mat-error *ngIf="hasError('kod')">
          {{ getErrorMessage('kod') }}
        </mat-error>
      </mat-form-field>

      <mat-form-field appearance="outline" class="full-width">
        <mat-label>Tip dostavljača</mat-label>
        <mat-select formControlName="tip" required>
          <mat-option *ngFor="let tip of tipOptions" [value]="tip.value">
            {{ tip.label }}
          </mat-option>
        </mat-select>
        <mat-error *ngIf="hasError('tip')">
          {{ getErrorMessage('tip') }}
        </mat-error>
      </mat-form-field>

      <mat-checkbox formControlName="aktivan">Aktivan</mat-checkbox>

      <div class="form-actions">
        <button type="button" mat-stroked-button (click)="onCancel()" [disabled]="isLoading">
          <mat-icon>close</mat-icon>
          ODUSTANI
        </button>
        <button type="submit" mat-raised-button color="primary" [disabled]="form.invalid || isLoading">
          <mat-icon>save</mat-icon>
          SAČUVAJ
        </button>
      </div>
    </form>
  </div>
</div>
```

---

### 2. `DostavljaciEditComponent` — nema `tipOptions`

**Greška:** `TS2339: Property 'tipOptions' does not exist on type 'DostavljaciEditComponent'`

Template (`dostavljaci-edit.component.html` linija 51) radi `*ngFor="let tip of tipOptions"`, a u `.ts` to nije deklarisano. Na add komponenti **jeste**.

**Šta uraditi:** u `dostavljaci-edit.component.ts` dodaj isto kao na add:

```ts
import { ..., DostavljacTip } from '.../dostavljaci-api.model';

DostavljacTip = DostavljacTip;
tipOptions = [
  { value: DostavljacTip.Ekstern, label: 'Ekstern' },
  { value: DostavljacTip.Intern, label: 'Intern' },
  { value: DostavljacTip.Freelancer, label: 'Freelancer' },
];
```

Bez ovoga edit forma ne može ni da se kompajlira.

---

## Prioritet 1 — radi build, ali feature ne radi ispravno

### 3. Edit navigacija ne odgovara ruti

Ruta:

```
dostavljaci/:id/edit   →  /admin/dostavljaci/5/edit
```

U listi:

```ts
this.router.navigate(['edit', x.id], { relativeTo: this.route });
```

To ide na `/admin/dostavljaci/edit/5` — **nema takve rute**.

**Popravka (kao kod proizvoda):**

```ts
this.router.navigate(['/admin/dostavljaci', x.id, 'edit']);
```

`onCreate` sa `['add']` + `relativeTo` je OK jer ruta jeste `dostavljaci/add`.

---

### 4. Tabela: pokvaren `*matRowDef`

U `dostavljaci.component.html`:

```html
<tr mat-row *matRowDef="displayedColumns"></tr>
```

Mora biti:

```html
<tr mat-row *matRowDef="let row; columns: displayedColumns"></tr>
```

Bez `let row; columns:` redovi se ne renderuju (ili tabela puca).

---

### 5. Pretraga nije povezana

- Input nema `[(ngModel)]`, nema `(keyup.enter)`, nema `(keydown)`.
- `searchValue`, `searchAction()` i `inputKeyDown()` u TS se **nigde ne koriste** iz templatea.
- `inputKeyDown` proverava `event.key == 'Event'` — to treba `'Enter'`.

**Popravka (kao products):**

```html
<input
  matInput
  placeholder="Pretraži dostavljače..."
  [(ngModel)]="searchValue"
  (keyup.enter)="searchAction()"
/>
```

Ili direktno `[(ngModel)]="request.search"` + `loadPagedData()`.

---

### 6. Edit: u formu se upisuje pogrešno polje `kod`

```ts
this.form.patchValue({
  naziv: response.naziv,
  kod: response.naziv,  // GREŠKA — treba response.kod
  tip: response.tip,
  aktivan: response.aktivan,
});
```

Kod polje će pokazivati naziv. Pri save-u se naziv može prepisati u kod i backend će odbiti (`Kod` max 3 karaktera).

---

### 7. Edit dugme „OBRISI“ zapravo otkazuje

```html
<button type="button" ... (click)="onCancel()">OBRISI</button>
```

`onCancel()` samo ide nazad na listu. Tekst treba **ODUSTANI**, ne OBRISI (brisanje je na listi).

---

## Prioritet 2 — sitnije, ali treba srediti

### Add / Edit TS

- Neiskorišteni importi: `forkJoin`, `ListDostavljacQueryDto`, `largePaging` (edit); `ListDostavljacQueryDto`, `largePaging` (add).
- Add: `initForm(false)` je OK; forma se kreira ručno — to je u skladu sa `BaseFormComponent` ako `loadData()` ostane prazan.
- Typo: `'Dostavljac uspjesnp azuriran'` → `uspješno ažuriran`.
- Loading tekst na edit: „Sačuvanje...“ → „Učitavanje...“ / „Spremanje...“ zavisno od stanja.

### Lista SCSS

- `.freelancer` badge ima `color: pink` i istu zelenu pozadinu kao intern — treba drugačija boja (npr. ljubičasta).
- `dostavljaci-add.component.scss` je prazan dok se stilovi ne prebace iz HTML-a.

### Validacija na frontu

Backend: `Naziv` max **150**, `Kod` max **3**. Na formi imaš `maxLength(3)` samo za kod; za naziv nema `maxLength(150)` — API može vratiti 400.

### Backend (nije razlog ovih Angular grešaka)

- `GetById` i `List` imaju `[AllowAnonymous]` — Create/Update/Delete su `AdminOnly`. Ako ostali katalozi nisu anonymous, uskladi politiku.
- List search filtrira samo po `Naziv`, ne po `Kod`.
- Validatori ne proveravaju unique `Kod` (ako je to traženo na ispitu, dodaj).

---

## Šta je urađeno dobro

- API servis (`list`, `getById`, `create`, `update`, `delete`) prati ostatak projekta.
- Add koristi `BaseFormComponent`, `ToasterService`, `navigate(['/admin/dostavljaci'])` sa **nizom** (ispravno).
- Edit validacija ID-a: `this.router.navigate(['/admin/dostavljaci'])` je sada ispravna.
- Rute i `AdminModule` deklaracije za add/edit postoje.
- Lista: kolone, tip badge, delete dialog, paginator `app-fit-paginator-bar`.
- Backend CQRS (Create/Update/Delete/GetById/List) + FluentValidation za naziv/kod/tip.

---

## Redoslijed rada

1. Prebaci SCSS iz add `.html` u `.scss`, stavi pravi HTML u add template.
2. Dodaj `tipOptions` (i import `DostavljacTip`) na edit komponentu.
3. Pokreni app — NG5002 i TS2339 treba da nestanu.
4. Popravi `*matRowDef`, search binding, edit navigaciju, `kod: response.kod`, tekst dugmeta Odustani.

Nakon 1–2 build prolazi. Nakon 4 CRUD/lista/pretraga rade kako treba.
