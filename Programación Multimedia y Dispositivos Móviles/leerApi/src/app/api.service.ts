import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private url = 'https://my-json-server.typicode.com/typicode/demo/posts';

  constructor(private http: HttpClient) { }

  getDatos(): Observable<any> {
    
    return this.http.get<any>(this.url);
  }

  PostDatos(): Observable<any> {
    
    return this.http.post<any>(this.url,{id: 4, title: "Post 4"} );
  }
}
