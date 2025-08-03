import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

import { PatternService } from '../../services/pattern.service';
import { PatternExplanation, ExecutionResult } from '../../models/pattern.model';

@Component({
  selector: 'app-structural-patterns',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatExpansionModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressSpinnerModule,
    MatSnackBarModule
  ],
  template: `
    <div class="patterns-header">
      <h1><mat-icon>architecture</mat-icon> Padrões Estruturais</h1>
      <p>Descubra como adaptar e conectar diferentes realidades através dos padrões estruturais</p>
    </div>

    <mat-card class="pattern-card">
      <mat-card-header>
        <mat-icon mat-card-avatar>translate</mat-icon>
        <mat-card-title>Adapter - José como Intérprete no Egito</mat-card-title>
      </mat-card-header>
      <mat-card-content>
        <div *ngIf="adapterExplanation" class="explanation">
          <div class="biblical-theme">
            <h3>{{adapterExplanation.titulo}}</h3>
            <p class="verse">{{adapterExplanation.versiculo}}</p>
          </div>
          <p><strong>O que é:</strong> {{adapterExplanation.oQueEh}}</p>
          <p><strong>Explicação:</strong> {{adapterExplanation.explicacao}}</p>
          <p><strong>Exemplo Bíblico:</strong> {{adapterExplanation.exemploBiblico}}</p>
          
          <mat-expansion-panel>
            <mat-expansion-panel-header>
              <mat-panel-title>Como Funciona</mat-panel-title>
            </mat-expansion-panel-header>
            <ul>
              <li *ngFor="let item of adapterExplanation.funcionamento">{{item}}</li>
            </ul>
          </mat-expansion-panel>

          <div class="code-example">
            <h4>Exemplo de Código:</h4>
            <pre><code>{{adapterExplanation.codigo}}</code></pre>
          </div>
        </div>

        <div class="example-section">
          <h4>Teste o Padrão Adapter</h4>
          <p>José interpreta os sonhos do Faraó, adaptando a mensagem divina para o contexto egípcio.</p>
          
          <mat-form-field>
            <mat-label>Sonho do Faraó</mat-label>
            <textarea matInput 
                      [(ngModel)]="sonhoFarao" 
                      placeholder="Ex: Sonhei com sete vacas gordas e sete vacas magras..."
                      rows="3">
            </textarea>
          </mat-form-field>
          
          <button mat-raised-button color="primary" 
                  (click)="executeAdapter()" 
                  [disabled]="loading">
            <mat-icon>translate</mat-icon>
            Interpretar Sonho
          </button>
        </div>

        <div *ngIf="adapterResult" class="result-section">
          <div class="success-message">
            <h4>Interpretação de José:</h4>
            <p>{{adapterResult.mensagem}}</p>
          </div>
        </div>
      </mat-card-content>
    </mat-card>

    <div class="pattern-info">
      <mat-card>
        <mat-card-header>
          <mat-icon mat-card-avatar>info</mat-icon>
          <mat-card-title>Sobre o Padrão Adapter</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          <p>
            O padrão Adapter é como José no Egito: ele serve como um intermediário que traduz 
            e adapta mensagens entre duas partes que não conseguem se comunicar diretamente.
          </p>
          <p>
            <strong>Analogia Bíblica:</strong> Assim como José interpretava os sonhos do Faraó, 
            traduzindo a mensagem divina para o contexto e linguagem egípcia, o Adapter 
            converte a interface de uma classe para outra interface esperada pelo cliente.
          </p>
          <p>
            <strong>Aplicações Práticas:</strong>
          </p>
          <ul>
            <li>Integração de sistemas legados</li>
            <li>Adaptação de APIs de terceiros</li>
            <li>Conversão entre formatos de dados</li>
            <li>Compatibilidade entre versões de software</li>
          </ul>
        </mat-card-content>
      </mat-card>
    </div>

    <div *ngIf="loading" class="loading-spinner">
      <mat-spinner></mat-spinner>
    </div>
  `,
  styles: [`
    .patterns-header {
      text-align: center;
      margin-bottom: 32px;
    }

    .patterns-header h1 {
      display: flex;
      align-items: center;
      justify-content: center;
      gap: 12px;
      color: #2196F3;
    }

    .pattern-card {
      margin-bottom: 24px;
    }

    .biblical-theme {
      background: linear-gradient(135deg, #2196F3 0%, #1976D2 100%);
      color: white;
      padding: 20px;
      border-radius: 8px;
      margin-bottom: 20px;
    }

    .biblical-theme h3 {
      margin: 0 0 12px 0;
    }

    .verse {
      font-style: italic;
      opacity: 0.9;
      margin: 0;
    }

    .explanation {
      margin-bottom: 24px;
    }

    .explanation p {
      margin: 12px 0;
      line-height: 1.6;
    }

    .code-example {
      background: #f5f5f5;
      padding: 16px;
      border-radius: 8px;
      margin: 16px 0;
    }

    .code-example h4 {
      margin-top: 0;
      color: #333;
    }

    .code-example pre {
      background: #263238;
      color: #fff;
      padding: 16px;
      border-radius: 4px;
      overflow-x: auto;
      font-family: 'Courier New', monospace;
      font-size: 14px;
    }

    .example-section {
      background: #f5f5f5;
      padding: 20px;
      border-radius: 8px;
      margin: 20px 0;
    }

    .example-section h4 {
      margin-top: 0;
      color: #333;
    }

    .example-section mat-form-field {
      width: 100%;
      margin-bottom: 16px;
    }

    .result-section {
      margin-top: 20px;
    }

    .success-message {
      background-color: #e3f2fd;
      color: #1565c0;
      padding: 16px;
      border-radius: 4px;
      border-left: 4px solid #2196F3;
    }

    .success-message h4 {
      margin-top: 0;
      color: #1565c0;
    }

    .pattern-info {
      margin-top: 32px;
    }

    .pattern-info ul {
      margin: 16px 0;
      padding-left: 20px;
    }

    .pattern-info li {
      margin: 8px 0;
    }

    .loading-spinner {
      display: flex;
      justify-content: center;
      align-items: center;
      height: 200px;
    }

    mat-expansion-panel {
      margin: 16px 0;
    }
  `]
})
export class StructuralPatternsComponent implements OnInit {
  loading = false;
  adapterExplanation?: PatternExplanation;
  sonhoFarao = '';
  adapterResult?: ExecutionResult;

  constructor(
    private patternService: PatternService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.loadExplanation();
  }

  private loadExplanation(): void {
    this.loading = true;
    this.patternService.getAdapterExplanation().subscribe({
      next: (data) => {
        this.adapterExplanation = data;
        this.loading = false;
      },
      error: (error) => {
        this.handleError('Erro ao carregar explicação do Adapter', error);
        this.loading = false;
      }
    });
  }

  executeAdapter(): void {
    if (!this.sonhoFarao.trim()) {
      this.snackBar.open('Por favor, descreva o sonho do Faraó', 'Fechar', { duration: 3000 });
      return;
    }

    this.loading = true;
    this.patternService.executeAdapterExample(this.sonhoFarao).subscribe({
      next: (result) => {
        this.adapterResult = result;
        this.loading = false;
      },
      error: (error) => {
        this.handleError('Erro ao executar Adapter', error);
        this.loading = false;
      }
    });
  }

  private handleError(message: string, error: any): void {
    console.error(message, error);
    this.snackBar.open(message, 'Fechar', { duration: 5000 });
  }
}
