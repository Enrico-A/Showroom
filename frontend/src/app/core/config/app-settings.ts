import { environment } from '../../../environments/environment';

export interface AppSettings {
  readonly apiBaseUrl: string;
}

export const appSettings: AppSettings = {
  apiBaseUrl: environment.apiBaseUrl
};
