import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatCardModule } from '@angular/material/card';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatExpansionModule } from '@angular/material/expansion';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';

import { PatternService } from '../../services/pattern.service';
import { PatternExplanation, ExecutionResult, HistoriaBiblica } from '../../models/pattern.model';

@Component({
  selector: 'app-creational-patterns',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatCardModule,
    MatButtonModule,
    MatIconModule,
    MatTabsModule,
    MatExpansionModule,
    MatFormFieldModule,
    MatInputModule,
    MatProgressSpinnerModule,
    MatSnackBarModule
  ],
  template: `
    <div class="patterns-header">
      <h1><mat-icon>build</mat-icon> Padrões Criacionais</h1>
      <p>Explore como Deus cria e chama seus servos através dos padrões de criação de objetos</p>
    </div>

    <mat-tab-group>
      <!-- Factory Method Tab -->
      <mat-tab label="Factory Method">
        <div class="tab-content">
          <mat-card class="pattern-card">
            <mat-card-header>
              <mat-icon mat-card-avatar>person_add</mat-icon>
              <mat-card-title>Factory Method - Chamado dos Profetas</mat-card-title>
            </mat-card-header>
            <mat-card-content>
              <div *ngIf="factoryMethodExplanation" class="explanation">
                <div class="biblical-theme">
                  <h3>{{factoryMethodExplanation.titulo}}</h3>
                  <p class="verse">{{factoryMethodExplanation.versiculo}}</p>
                </div>
                <p><strong>O que é:</strong> {{factoryMethodExplanation.oQueEh}}</p>
                <p><strong>Explicação:</strong> {{factoryMethodExplanation.explicacao}}</p>
                <p><strong>Exemplo Bíblico:</strong> {{factoryMethodExplanation.exemploBiblico}}</p>
                
                <mat-expansion-panel>
                  <mat-expansion-panel-header>
                    <mat-panel-title>Como Funciona</mat-panel-title>
                  </mat-expansion-panel-header>
                  <ul>
                    <li *ngFor="let item of factoryMethodExplanation.funcionamento">{{item}}</li>
                  </ul>
                </mat-expansion-panel>
              </div>

              <div class="example-section">
                <h4>Teste o Padrão</h4>
                <mat-form-field>
                  <mat-label>Nome do Profeta</mat-label>
                  <input matInput [(ngModel)]="selectedProphet" placeholder="Ex: Moisés, Samuel, Jeremias">
                </mat-form-field>
                <button mat-raised-button color="primary" 
                        (click)="executeFactoryMethod()" 
                        [disabled]="loading">
                  <mat-icon>play_arrow</mat-icon>
                  Criar Profeta
                </button>
              </div>

              <div *ngIf="factoryMethodResult" class="result-section">
                <div class="success-message">
                  <strong>Resultado:</strong> {{factoryMethodResult.mensagem}}
                  <br><strong>Tipo:</strong> {{factoryMethodResult.tipo}}
                </div>
              </div>
            </mat-card-content>
          </mat-card>
        </div>
      </mat-tab>

      <!-- Singleton Tab -->
      <mat-tab label="Singleton">
        <div class="tab-content">
          <mat-card class="pattern-card">
            <mat-card-header>
              <mat-icon mat-card-avatar>looks_one</mat-icon>
              <mat-card-title>Singleton - Arca de Noé e Histórias Bíblicas</mat-card-title>
            </mat-card-header>
            <mat-card-content>
              <div *ngIf="singletonExplanation" class="explanation">
                <div class="biblical-theme">
                  <h3>{{singletonExplanation.titulo}}</h3>
                  <p class="verse">{{singletonExplanation.versiculo}}</p>
                </div>
                <p><strong>O que é:</strong> {{singletonExplanation.oQueEh}}</p>
                <p><strong>Explicação:</strong> {{singletonExplanation.explicacao}}</p>
              </div>

              <div class="examples-grid">
                <!-- História Bíblica Example -->
                <div class="example-section">
                  <h4>Repositório de Histórias Bíblicas</h4>
                  <mat-form-field>
                    <mat-label>Título</mat-label>
                    <input matInput [(ngModel)]="novaHistoria.titulo" placeholder="Ex: A Criação">
                  </mat-form-field>
                  <mat-form-field>
                    <mat-label>Referência</mat-label>
                    <input matInput [(ngModel)]="novaHistoria.referencia" placeholder="Ex: Gênesis 1">
                  </mat-form-field>
                  <mat-form-field>
                    <mat-label>Resumo</mat-label>
                    <input matInput [(ngModel)]="novaHistoria.resumo" placeholder="Breve resumo da história">
                  </mat-form-field>
                  <button mat-raised-button color="primary" 
                          (click)="executeSingletonHistorias()" 
                          [disabled]="loading">
                    <mat-icon>add</mat-icon>
                    Adicionar História
                  </button>
                </div>

                <!-- Arca de Noé Example -->
                <div class="example-section">
                  <h4>Arca de Noé</h4>
                  <mat-form-field>
                    <mat-label>Nome do Passageiro</mat-label>
                    <input matInput [(ngModel)]="novoPassageiro" placeholder="Ex: Noé, Pomba">
                  </mat-form-field>
                  <button mat-raised-button color="primary" 
                          (click)="executeSingletonArca()" 
                          [disabled]="loading">
                    <mat-icon>directions_boat</mat-icon>
                    Embarcar na Arca
                  </button>
                </div>
              </div>

              <div *ngIf="singletonResult" class="result-section">
                <div class="success-message">
                  <strong>Resultado:</strong> {{singletonResult.mensagem}}
                  <div *ngIf="singletonResult.todas">
                    <strong>Todas as histórias:</strong>
                    <ul>
                      <li *ngFor="let historia of singletonResult.todas">
                        {{historia.titulo}} ({{historia.referencia}})
                      </li>
                    </ul>
                  </div>
                  <div *ngIf="singletonResult.passageiros">
                    <strong>Passageiros na Arca:</strong> {{singletonResult.passageiros.join(', ')}}
                    <br><strong>Mesma Instância:</strong> {{singletonResult.mesmaInstancia ? 'Sim' : 'Não'}}
                  </div>
                </div>
              </div>
            </mat-card-content>
          </mat-card>
        </div>
      </mat-tab>

      <!-- Abstract Factory Tab -->
      <mat-tab label="Abstract Factory">
        <div class="tab-content">
          <mat-card class="pattern-card">
            <mat-card-header>
              <mat-icon mat-card-avatar>factory</mat-icon>
              <mat-card-title>Abstract Factory - Pragas do Egito</mat-card-title>
            </mat-card-header>
            <mat-card-content>
              <div *ngIf="abstractFactoryExplanation" class="explanation">
                <div class="biblical-theme">
                  <h3>{{abstractFactoryExplanation.titulo}}</h3>
                  <p class="verse">{{abstractFactoryExplanation.versiculo}}</p>
                </div>
                <p><strong>O que é:</strong> {{abstractFactoryExplanation.oQueEh}}</p>
                <p><strong>Explicação:</strong> {{abstractFactoryExplanation.explicacao}}</p>
                <p><strong>Exemplo Bíblico:</strong> {{abstractFactoryExplanation.exemploBiblico}}</p>
              </div>

              <div class="example-section">
                <h4>Criar Praga do Egito</h4>
                <mat-form-field>
                  <mat-label>Tipo de Praga</mat-label>
                  <input matInput [(ngModel)]="tipoPraga" placeholder="Ex: Gafanhotos, Rãs, Sangue">
                </mat-form-field>
                <button mat-raised-button color="primary" 
                        (click)="executeAbstractFactory()" 
                        [disabled]="loading">
                  <mat-icon>bug_report</mat-icon>
                  Criar Praga
                </button>
              </div>

              <div *ngIf="abstractFactoryResult" class="result-section">
                <div class="success-message">
                  <strong>Resultado:</strong> {{abstractFactoryResult.mensagem}}
                </div>
              </div>
            </mat-card-content>
          </mat-card>
        </div>
      </mat-tab>
    </mat-tab-group>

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
      color: #4CAF50;
    }

    .tab-content {
      padding: 24px 0;
    }

    .pattern-card {
      margin-bottom: 24px;
    }

    .biblical-theme {
      background: linear-gradient(135deg, #4CAF50 0%, #45a049 100%);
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

    .examples-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
      gap: 24px;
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
      background-color: #e8f5e8;
      color: #2e7d32;
      padding: 16px;
      border-radius: 4px;
      border-left: 4px solid #4CAF50;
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

    @media (max-width: 768px) {
      .examples-grid {
        grid-template-columns: 1fr;
      }
    }
  `]
})
export class CreationalPatternsComponent implements OnInit {
  loading = false;
  
  // Factory Method
  factoryMethodExplanation?: PatternExplanation;
  selectedProphet = '';
  factoryMethodResult?: ExecutionResult;
  
  // Singleton
  singletonExplanation?: PatternExplanation;
  novaHistoria: HistoriaBiblica = { titulo: '', referencia: '', resumo: '' };
  novoPassageiro = '';
  singletonResult?: ExecutionResult;
  
  // Abstract Factory
  abstractFactoryExplanation?: PatternExplanation;
  tipoPraga = '';
  abstractFactoryResult?: ExecutionResult;

  constructor(
    private patternService: PatternService,
    private snackBar: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.loadExplanations();
  }

  private loadExplanations(): void {
    this.loading = true;
    
    // Load Factory Method explanation
    this.patternService.getFactoryMethodExplanation().subscribe({
      next: (data) => this.factoryMethodExplanation = data,
      error: (error) => this.handleError('Erro ao carregar explicação do Factory Method', error)
    });

    // Load Singleton explanation
    this.patternService.getSingletonExplanation().subscribe({
      next: (data) => this.singletonExplanation = data,
      error: (error) => this.handleError('Erro ao carregar explicação do Singleton', error)
    });

    // Load Abstract Factory explanation
    this.patternService.getAbstractFactoryExplanation().subscribe({
      next: (data) => {
        this.abstractFactoryExplanation = data;
        this.loading = false;
      },
      error: (error) => {
        this.handleError('Erro ao carregar explicação do Abstract Factory', error);
        this.loading = false;
      }
    });
  }

  executeFactoryMethod(): void {
    if (!this.selectedProphet.trim()) {
      this.snackBar.open('Por favor, digite o nome de um profeta', 'Fechar', { duration: 3000 });
      return;
    }

    this.loading = true;
    this.patternService.executeFactoryMethodExample(this.selectedProphet).subscribe({
      next: (result) => {
        this.factoryMethodResult = result;
        this.loading = false;
      },
      error: (error) => {
        this.handleError('Erro ao executar Factory Method', error);
        this.loading = false;
      }
    });
  }

  executeSingletonHistorias(): void {
    if (!this.novaHistoria.titulo || !this.novaHistoria.referencia || !this.novaHistoria.resumo) {
      this.snackBar.open('Por favor, preencha todos os campos da história', 'Fechar', { duration: 3000 });
      return;
    }

    this.loading = true;
    this.patternService.executeSingletonHistoriasExample(this.novaHistoria).subscribe({
      next: (result) => {
        this.singletonResult = result;
        this.novaHistoria = { titulo: '', referencia: '', resumo: '' };
        this.loading = false;
      },
      error: (error) => {
        this.handleError('Erro ao executar Singleton (Histórias)', error);
        this.loading = false;
      }
    });
  }

  executeSingletonArca(): void {
    if (!this.novoPassageiro.trim()) {
      this.snackBar.open('Por favor, digite o nome do passageiro', 'Fechar', { duration: 3000 });
      return;
    }

    this.loading = true;
    this.patternService.executeSingletonArcaExample(this.novoPassageiro).subscribe({
      next: (result) => {
        this.singletonResult = result;
        this.novoPassageiro = '';
        this.loading = false;
      },
      error: (error) => {
        this.handleError('Erro ao executar Singleton (Arca)', error);
        this.loading = false;
      }
    });
  }

  executeAbstractFactory(): void {
    if (!this.tipoPraga.trim()) {
      this.snackBar.open('Por favor, digite o tipo de praga', 'Fechar', { duration: 3000 });
      return;
    }

    this.loading = true;
    this.patternService.executeAbstractFactoryExample(this.tipoPraga).subscribe({
      next: (result) => {
        this.abstractFactoryResult = result;
        this.loading = false;
      },
      error: (error) => {
        this.handleError('Erro ao executar Abstract Factory', error);
        this.loading = false;
      }
    });
  }

  private handleError(message: string, error: any): void {
    console.error(message, error);
    this.snackBar.open(message, 'Fechar', { duration: 5000 });
  }
}
