import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class UtilService {
  isValidFilePath(filePath: string): boolean {
    const trimmedPath = filePath.trim();
    const pathPattern = /^([a-zA-Z]:[\\/])?[^<>:"|?*]+$/;

    return pathPattern.test(trimmedPath);
  }


  isValidPurpose(purpose: string, minLength: number = 10): boolean {
    return purpose.trim().length >= minLength;
  }
}