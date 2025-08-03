export interface PatternModel {
  id: number;
  name: string;
  category: PatternCategory;
  description: string;
  biblicalTheme: string;
  verse: string;
  implementation: string;
  example: string;
}

export interface PatternExplanation {
  titulo: string;
  versiculo: string;
  explicacao: string;
  oQueEh: string;
  exemploBiblico?: string;
  codigo: string;
  funcionamento: string[];
  aprendizado: string;
  exemplos?: any[];
}

export interface ExecutionResult {
  success: boolean;
  result?: any;
  error?: string;
  mensagem?: string;
  tipo?: string;
  todas?: any[];
  passageiros?: string[];
  mesmaInstancia?: boolean;
}

export interface PatternExecutionRequest {
  patternId: number;
  parameters: { [key: string]: any };
}

export interface HistoriaBiblica {
  titulo: string;
  referencia: string;
  resumo: string;
}

export enum PatternCategory {
  Creational = 'Creational',
  Structural = 'Structural',
  Behavioral = 'Behavioral'
}

export interface PatternCategoryInfo {
  name: string;
  description: string;
  color: string;
  icon: string;
}
