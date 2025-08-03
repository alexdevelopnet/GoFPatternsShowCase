import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [
    CommonModule,
    RouterModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule
  ],
  template: `
    <div class="hero-section">
      <h1>GoF Patterns com Temas Bíblicos</h1>
      <p class="hero-subtitle">
        Aprenda os padrões de design Gang of Four através de narrativas bíblicas inspiradoras
      </p>
      <div class="biblical-verse">
        <p><em>"Toda Escritura é inspirada por Deus e útil para o ensino..." - 2 Timóteo 3:16</em></p>
      </div>
    </div>

    <div class="categories-grid">
      <mat-card class="category-card creational" routerLink="/creational">
        <mat-card-header>
          <mat-icon mat-card-avatar>build</mat-icon>
          <mat-card-title>Padrões Criacionais</mat-card-title>
          <mat-card-subtitle>Criação de objetos com sabedoria divina</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <p>Explore como Deus cria e chama seus servos através dos padrões:</p>
          <ul>
            <li><strong>Factory Method</strong> - Chamado dos Profetas</li>
            <li><strong>Singleton</strong> - A Arca de Noé e Histórias Bíblicas</li>
            <li><strong>Abstract Factory</strong> - As Pragas do Egito</li>
          </ul>
        </mat-card-content>
        <mat-card-actions>
          <button mat-raised-button color="primary">
            <mat-icon>arrow_forward</mat-icon>
            Explorar
          </button>
        </mat-card-actions>
      </mat-card>

      <mat-card class="category-card structural" routerLink="/structural">
        <mat-card-header>
          <mat-icon mat-card-avatar>architecture</mat-icon>
          <mat-card-title>Padrões Estruturais</mat-card-title>
          <mat-card-subtitle>Estruturas que conectam mundos</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <p>Descubra como adaptar e conectar diferentes realidades:</p>
          <ul>
            <li><strong>Adapter</strong> - José como Intérprete no Egito</li>
          </ul>
        </mat-card-content>
        <mat-card-actions>
          <button mat-raised-button color="primary">
            <mat-icon>arrow_forward</mat-icon>
            Explorar
          </button>
        </mat-card-actions>
      </mat-card>

      <mat-card class="category-card behavioral" routerLink="/behavioral">
        <mat-card-header>
          <mat-icon mat-card-avatar>psychology</mat-icon>
          <mat-card-title>Padrões Comportamentais</mat-card-title>
          <mat-card-subtitle>Comportamentos e missões divinas</mat-card-subtitle>
        </mat-card-header>
        <mat-card-content>
          <p>Aprenda sobre responsabilidades e comandos através de:</p>
          <ul>
            <li><strong>Command</strong> - A Missão dos Discípulos</li>
          </ul>
        </mat-card-content>
        <mat-card-actions>
          <button mat-raised-button color="primary">
            <mat-icon>arrow_forward</mat-icon>
            Explorar
          </button>
        </mat-card-actions>
      </mat-card>
    </div>

    <div class="about-section">
      <mat-card>
        <mat-card-header>
          <mat-icon mat-card-avatar>info</mat-icon>
          <mat-card-title>Sobre o Projeto</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          <p>
            Este projeto educacional combina o aprendizado de padrões de design de software 
            com narrativas bíblicas, tornando o conteúdo mais memorável e engajante. 
            Cada padrão GoF é apresentado com um tema bíblico correspondente e versículos relacionados.
          </p>
          <p>
            <strong>Tecnologias utilizadas:</strong> Angular, .NET 9, ASP.NET Core Web API, 
            Clean Architecture, Material Design
          </p>
        </mat-card-content>
      </mat-card>
    </div>
  `,
  styles: [`
    .hero-section {
      text-align: center;
      padding: 40px 20px;
      background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
      color: white;
      border-radius: 12px;
      margin-bottom: 40px;
    }

    .hero-section h1 {
      font-size: 2.5rem;
      margin-bottom: 16px;
      font-weight: 300;
    }

    .hero-subtitle {
      font-size: 1.2rem;
      margin-bottom: 24px;
      opacity: 0.9;
    }

    .biblical-verse {
      background: rgba(255, 255, 255, 0.1);
      padding: 16px;
      border-radius: 8px;
      margin-top: 24px;
    }

    .categories-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(350px, 1fr));
      gap: 24px;
      margin-bottom: 40px;
    }

    .category-card {
      cursor: pointer;
      transition: all 0.3s ease;
      height: 100%;
    }

    .category-card:hover {
      transform: translateY(-4px);
      box-shadow: 0 8px 16px rgba(0,0,0,0.15);
    }

    .category-card.creational {
      border-left: 6px solid #4CAF50;
    }

    .category-card.structural {
      border-left: 6px solid #2196F3;
    }

    .category-card.behavioral {
      border-left: 6px solid #FF9800;
    }

    .category-card ul {
      margin: 16px 0;
      padding-left: 20px;
    }

    .category-card li {
      margin: 8px 0;
    }

    .about-section {
      margin-top: 40px;
    }

    mat-card-actions {
      padding: 16px;
    }

    @media (max-width: 768px) {
      .hero-section h1 {
        font-size: 2rem;
      }
      
      .categories-grid {
        grid-template-columns: 1fr;
      }
    }
  `]
})
export class HomeComponent {
}
