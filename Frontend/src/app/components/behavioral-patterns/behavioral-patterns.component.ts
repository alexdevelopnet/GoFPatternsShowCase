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
  selector: 'app-behavioral-patterns',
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
      <h1><mat-icon>psychology</mat-icon> Padrões Comportamentais</h1>
      <p>Aprenda sobre responsabilidades e comandos através das missões divinas</p>
    </div>

    <mat-card class="pattern-card">
      <mat-card-header>
        <mat-icon mat-card-avatar>send</mat-icon>
        <mat-card-title>Command - A Missão dos Discípulos</mat-card-title>
      </mat-card-header>
      <mat-card-content>
        <div *ngIf="commandExplanation" class="explanation">
          <div class="biblical-theme">
            <h3>{{commandExplanation.titulo}}</h3>
            <p class="verse">{{commandExplanation.versiculo}}</p>
          </div>
          <p><strong>O que é:</strong> {{commandExplanation.oQueEh}}</p>
          <p><strong>Explicação:</strong> {{commandExplanation.explicacao}}</p>
          <p><strong>Exemplo Bíblico:</strong> {{commandExplanation.exemploBiblico}}</p>
          
          <mat-expansion-panel>
            <mat-expansion-panel-header>
              <mat-panel-title>Como Funciona</mat-panel-title>
            </mat-expansion-panel-header>
            <ul>
              <li *ngFor="let item of commandExplanation.funcionamento">{{item}}</li>
            </ul>
          </mat-expansion-panel>

          <div class="code-example">
            <h4>Exemplo de Código:</h4>
            <pre><code>{{commandExplanation.codigo}}</code></pre>
          </div>
        </div>

        <div class="example-section">
          <h4>Teste o Padrão Command</h4>
          <p>Jesus envia os discípulos em missão. Cada comando é encapsulado e pode ser executado por diferentes discípulos.</p>
          
          <mat-form-field>
            <mat-label>Nome do Discípulo</mat-label>
            <input matInput 
                   [(ngModel)]="nomeDiscipulo" 
                   placeholder="Ex: Pedro, João, André, Tiago...">
          </mat-form-field>
          
          <button mat-raised-button color="primary" 
                  (click)="executeCommand()" 
                  [disabled]="loading">
            <mat-icon>send</mat-icon>
            Enviar em Missão
          </button>
        </div>

        <div *ngIf="commandResult" class="result-section">
          <div class="success-message">
            <h4>Resultado da Missão:</h4>
            <p>{{commandResult.mensagem}}</p>
          </div>
        </div>
      </mat-card-content>
    </mat-card>

    <div class="pattern-info">
      <mat-card>
        <mat-card-header>
          <mat-icon mat-card-avatar>info</mat-icon>
          <mat-card-title>Sobre o Padrão Command</mat-card-title>
        </mat-card-header>
        <mat-card-content>
          <p>
            O padrão Command é como a Grande Comissão: Jesus encapsula comandos específicos 
            (pregar, curar, batizar) e os envia aos discípulos para execução.
          </p>
          <p>
            <strong>Analogia Bíblica:</strong> Assim como Jesus dá comandos específicos aos 
            discípulos que podem ser executados, armazenados, repetidos ou até mesmo desfeitos, 
            o Command encapsula uma solicitação como um objeto.
          </p>
          <p>
            <strong>Vantagens do Padrão:</strong>
          </p>
          <ul>
            <li><strong>Desacoplamento:</strong> Separa quem emite o comando de quem executa</li>
            <li><strong>Flexibilidade:</strong> Comandos podem ser parametrizados</li>
            <li><strong>Histórico:</strong> Permite manter registro de ações executadas</li>
            <li><strong>Desfazer:</strong> Possibilita reverter operações</li>
            <li><strong>Fila:</strong> Comandos podem ser enfileirados para execução posterior</li>
          </ul>
          <p>
            <strong>Aplicações Práticas:</strong>
          </p>
          <ul>
            <li>Sistemas de undo/redo em editores</li>
            <li>Filas de processamento de tarefas</li>
            <li>Macros e automação</li>
            <li>Sistemas de log e auditoria</li>
            <li>Interfaces gráficas com botões e menus</li>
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
      color: #FF9800;
    }

    .pattern-card {
      margin-bottom: 24px;
    }

    .biblical-theme {
      background: linear-gradient(135deg, #FF9800 0%, #F57C00 100%);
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
      background-color: #fff3e0;
      color: #e65100;
      padding: 16px;
      border-radius: 4px;
      border-left: 4px solid #FF9800;
    }

    .success-message h4 {
      margin-top: 0;
      color: #e65100;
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
export class BehavioralPatternsComponent implements OnInit {
  loading = false;
  commandExplanation?: PatternExplanation;
  nomeDiscipulo = '';
  commandResult?: ExecutionResult;

  constructor(
    private patternService: PatternService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.loadExplanation();
  }

  private loadExplanation(): void {
    this.loading = true;
    this.patternService.getCommandExplanation().subscribe({
      next: (data) => {
        this.commandExplanation = data;
        this.loading = false;
      },
      error: (error) => {
        this.handleError('Erro ao carregar explicação do Command', error);
        this.loading = false;
      }
    });
  }

  executeCommand(): void {
    if (!this.nomeDiscipulo.trim()) {
      this.snackBar.open('Por favor, digite o nome do discípulo', 'Fechar', { duration: 3000 });
      return;
    }

    this.loading = true;
    this.patternService.executeCommandExample(this.nomeDiscipulo).subscribe({
      next: (result) => {
        this.commandResult = result;
        this.loading = false;
      },
      error: (error) => {
        this.handleError('Erro ao executar Command', error);
        this.loading = false;
      }
    });
  }

  private handleError(message: string, error: any): void {
    console.error(message, error);
    this.snackBar.open(message, 'Fechar', { duration: 5000 });
  }
}
