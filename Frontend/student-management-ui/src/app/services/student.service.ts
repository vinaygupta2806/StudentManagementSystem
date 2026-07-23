import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Student } from '../model';
import { environment } from '../environment';

@Injectable({
  providedIn: 'root'
})

export class StudentService {

  private apiUrl = `${environment.apiUrl}/Student`;

  constructor(private http: HttpClient) {}

  getStudents(): Observable<Student[]> {
    return this.http.get<Student[]>(`${this.apiUrl}/getAllStudents`);
  }

  getStudentById(id: number): Observable<Student> {
    return this.http.get<Student>(`${this.apiUrl}/getStudentById?id=${id}`);
  }

  getStudentByName(name: string): Observable<Student> {
    return this.http.get<Student>(`${this.apiUrl}/getStudentByName?name=${name}`);
  }

  addStudent(student: Student) {
    return this.http.post(`${this.apiUrl}/addStudent`, student);
  }

  updateStudent(student: Student) {
    return this.http.put(`${this.apiUrl}/updateStudent`, student);
  }

  deleteStudent(id: number) {
    return this.http.delete(`${this.apiUrl}/deleteStudent?id=${id}`);
  }
}