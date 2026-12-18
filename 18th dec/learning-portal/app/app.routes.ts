import { Routes } from '@angular/router';
import { authGuard } from './auth-guard';
import { Home } from './home/home';
import { Courses } from './courses/courses';
import { Dashboard } from './dashboard/dashboard';
import { Login } from './login/login';
import { CourseDetails } from './course-details/course-details';
export const routes: Routes = [
    {path: '', component: Home},
    {path: 'courses', component: Courses},
    {path: 'dashboard', component: Dashboard, canActivate: [authGuard]},
    {path: 'login', component: Login},
    {path: 'courses/:id', component: CourseDetails}
];
