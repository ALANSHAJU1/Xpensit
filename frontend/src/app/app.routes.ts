import { Routes } from '@angular/router';
import { authGuard } from './guards/auth-guard';
import { Account } from './pages/account/account';
import { Activity } from './pages/activity/activity';
import { AddExpense } from './pages/add-expense/add-expense';
import { AddGroupExpense } from './pages/add-group-expense/add-group-expense';
import { AiChat } from './pages/ai-chat/ai-chat';
import { ChangePassword } from './pages/change-password/change-password';
import { Dashboard } from './pages/dashboard/dashboard';
import { ForgotPassword } from './pages/forgot-password/forgot-password';
import { GroupDetails } from './pages/group-details/group-details';
import { Groups } from './pages/groups/groups';
import { Login } from './pages/login/login';
import { ResetPassword } from './pages/reset-password/reset-password';
import { Signup } from './pages/signup/signup';

export const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  { path: 'login', component: Login },
  { path: 'signup', component: Signup },
  { path: 'forgot-password', component: ForgotPassword },
  { path: 'reset-password', component: ResetPassword },
  { path: 'dashboard', component: Dashboard, canActivate: [authGuard]},
  { path: 'groups', component: Groups, canActivate: [authGuard] },
  { path: 'account', component: Account, canActivate: [authGuard] },
  { path: 'activity', component: Activity, canActivate: [authGuard] },
  { path: 'add-expense', component: AddExpense, canActivate: [authGuard] },
  { path: 'groups/:id', component: GroupDetails, canActivate: [authGuard] },
  { path: 'groups/:id/add-expense', component: AddGroupExpense, canActivate: [authGuard] },
  { path: 'change-password', component: ChangePassword, canActivate: [authGuard] },
  {path: 'analytics',loadComponent: () => import('./pages/analytics/analytics').then(m => m.Analytics),canActivate: [authGuard]},
  {path: 'ai-chat',component: AiChat,canActivate: [authGuard]}
];