import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface CategoryDto {
    id: string;
    name: string;
    description?: string;
    colorHex?: string;
    productCount: number;
}

export interface CreateCategoryRequest {
    name: string;
    description?: string;
    colorHex?: string;
}

@Injectable({ providedIn: 'root' })
export class CategoryService {
    private readonly baseUrl = `${environment.apiUrl}/categories`;

    constructor(private http: HttpClient) { }

    getCategories(): Observable<CategoryDto[]> {
        return this.http.get<CategoryDto[]>(this.baseUrl);
    }

    createCategory(req: CreateCategoryRequest): Observable<{ id: string; message: string }> {
        return this.http.post<any>(this.baseUrl, req);
    }
}
