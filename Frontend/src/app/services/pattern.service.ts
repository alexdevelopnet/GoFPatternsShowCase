import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { PatternExplanation, ExecutionResult, HistoriaBiblica } from '../models/pattern.model';

@Injectable({
  providedIn: 'root'
})
export class PatternService {
  private readonly baseUrl = 'https://localhost:7001/api'; // Ajuste conforme necessário

  constructor(private http: HttpClient) { }

  // Creational Patterns
  getFactoryMethodExplanation(): Observable<PatternExplanation> {
    return this.http.get<PatternExplanation>(`${this.baseUrl}/creational-patterns/factory-method`);
  }

  executeFactoryMethodExample(nomeProfeta: string): Observable<ExecutionResult> {
    return this.http.post<ExecutionResult>(`${this.baseUrl}/creational-patterns/factory-method/exemplo`, `"${nomeProfeta}"`, {
      headers: { 'Content-Type': 'application/json' }
    });
  }

  getSingletonExplanation(): Observable<PatternExplanation> {
    return this.http.get<PatternExplanation>(`${this.baseUrl}/creational-patterns/singleton-didatico`);
  }

  executeSingletonHistoriasExample(historia: HistoriaBiblica): Observable<ExecutionResult> {
    return this.http.post<ExecutionResult>(`${this.baseUrl}/creational-patterns/singleton/exemplo-historias`, historia);
  }

  executeSingletonArcaExample(passageiro: string): Observable<ExecutionResult> {
    return this.http.post<ExecutionResult>(`${this.baseUrl}/creational-patterns/singleton/exemplo-arca`, `"${passageiro}"`, {
      headers: { 'Content-Type': 'application/json' }
    });
  }

  getAbstractFactoryExplanation(): Observable<PatternExplanation> {
    return this.http.get<PatternExplanation>(`${this.baseUrl}/creational-patterns/abstract-factory-didatico`);
  }

  executeAbstractFactoryExample(tipoPraga: string): Observable<ExecutionResult> {
    return this.http.post<ExecutionResult>(`${this.baseUrl}/creational-patterns/abstract-factory/exemplo`, `"${tipoPraga}"`, {
      headers: { 'Content-Type': 'application/json' }
    });
  }

  // Structural Patterns
  getAdapterExplanation(): Observable<PatternExplanation> {
    return this.http.get<PatternExplanation>(`${this.baseUrl}/structural-patterns/adapter`);
  }

  executeAdapterExample(sonho: string): Observable<ExecutionResult> {
    return this.http.post<ExecutionResult>(`${this.baseUrl}/structural-patterns/adapter/exemplo`, `"${sonho}"`, {
      headers: { 'Content-Type': 'application/json' }
    });
  }

  // Behavioral Patterns
  getCommandExplanation(): Observable<PatternExplanation> {
    return this.http.get<PatternExplanation>(`${this.baseUrl}/behavioral-patterns/command`);
  }

  executeCommandExample(nomeDiscipulo: string): Observable<ExecutionResult> {
    return this.http.post<ExecutionResult>(`${this.baseUrl}/behavioral-patterns/command/exemplo`, `"${nomeDiscipulo}"`, {
      headers: { 'Content-Type': 'application/json' }
    });
  }
}
