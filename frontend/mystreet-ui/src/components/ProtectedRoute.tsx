import {Navigate,useLocation} from "react-router-dom";import type {ReactNode} from "react";import {useAuth} from "../context/AuthContext";
export function ProtectedRoute({children}:{children:ReactNode}){const a=useAuth(),l=useLocation();return a.isAuthenticated?children:<Navigate to="/login" state={{from:l.pathname}} replace/>}
export function AdminRoute({children}:{children:ReactNode}){const a=useAuth();return !a.isAuthenticated?<Navigate to="/login" replace/>:a.isAdmin?children:<Navigate to="/unauthorized" replace/>}
