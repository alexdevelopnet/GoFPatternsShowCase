import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterOutlet, RouterModule } from '@angular/router';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule,
    RouterOutlet,
    RouterModule,
    MatToolbarModule,
    MatButtonModule,
    MatIconModule
  ],
  template: `
    <mat-toolbar color="primary">
      <mat-icon>book</mat-icon>
      <span style="margin-left: 8px;">GoF Patterns - Temas Bíblicos</span>
      <span class="spacer"></span>
      <button mat-button routerLink="/">
        <mat-icon>home</mat-icon>
        Início
      </button>
      <button mat-button routerLink="/creational">
        <mat-icon>build</mat-icon>
        Criacionais
      </button>
      <button mat-button routerLink="/structural">
        <mat-icon>architecture</mat-icon>
        Estruturais
      </button>
      <button mat-button routerLink="/behavioral">
        <mat-icon>psychology</mat-icon>
        Comportamentais
      </button>
    </mat-toolbar>
    
    <main class="container">
      <router-outlet></router-outlet>
    </main>
  `,
  styles: [`
    .spacer {
      flex: 1 1 auto;
    }
    
    .container {
      max-width: 1200px;
      margin: 0 auto;
      padding: 20px;
    }
    
    mat-toolbar {
      box-shadow: 0 2px 4px rgba(0,0,0,0.1);
    }
    
    button[mat-button] {
      margin: 0 4px;
    }
  `]
})
export class AppComponent {
  title = 'GoF Patterns - Padrões com Temas Bíblicos';
}
