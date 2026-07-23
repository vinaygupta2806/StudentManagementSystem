import { Component, OnInit } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { StudentService } from '../../services/student.service';
import { Student } from '../../model';

@Component({
  selector: 'student',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './student.component.html',
  styleUrls: ['./student.component.css'],
})
export class StudentComponent implements OnInit {

  students: Student[] = [];

  student: Student = {
    id: 0,
    name: '',
    email: '',
    age: 0,
    course: ''
  };

  constructor(private service: StudentService) {}

  ngOnInit(): void {
    this.loadStudents();
  }

  loadStudents() {
    this.service.getStudents().subscribe(data => {
      this.students = data;
    });
  }

  saveStudent() {

    if (this.student.id == 0) {
      this.service.addStudent(this.student).subscribe(() => {
        this.loadStudents();
        this.reset();
      });
    } else {
      this.service.updateStudent(this.student).subscribe(() => {
        this.loadStudents();
        this.reset();
      });
    }
  }

  editStudent(student: Student) {
    this.student = { ...student };
  }

  deleteStudent(id: number) {
    this.service.deleteStudent(id).subscribe(() => {
      this.loadStudents();
    });
  }

  reset() {
    this.student = {
      id: 0,
      name: '',
      email: '',
      age: 0,
      course: ''
    };
  }
}