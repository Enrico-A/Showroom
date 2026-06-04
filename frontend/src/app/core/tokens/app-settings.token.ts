import { InjectionToken } from '@angular/core';

import { AppSettings } from '../config/app-settings';

export const APP_SETTINGS = new InjectionToken<AppSettings>('APP_SETTINGS');
