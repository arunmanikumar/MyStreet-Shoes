import {createContext,useContext,useMemo,useState,type ReactNode} from "react";
import {authApi} from "../services/apiServices"; import type {AuthResponse,AuthUser} from "../types/models";
interface Value{user:AuthUser|null;isAuthenticated:boolean;isAdmin:boolean;login:(e:string,p:string)=>Promise<void>;register:(f:string,l:string,e:string,p:string)=>Promise<void>;logout:()=>void}
const C=createContext<Value|undefined>(undefined); const TK="mystreet_token",UK="mystreet_user";
function stored(){try{return JSON.parse(localStorage.getItem(UK)??"null") as AuthUser|null}catch{return null}}
export function AuthProvider({children}:{children:ReactNode}){const [user,setUser]=useState<AuthUser|null>(stored);const save=(r:AuthResponse)=>{localStorage.setItem(TK,r.token);const u={userId:r.userId,firstName:r.firstName,lastName:r.lastName,email:r.email,isAdmin:r.isAdmin};localStorage.setItem(UK,JSON.stringify(u));setUser(u)};const value=useMemo<Value>(()=>({user,isAuthenticated:!!user,isAdmin:user?.isAdmin??false,login:async(e,p)=>save(await authApi.login(e,p)),register:async(f,l,e,p)=>save(await authApi.register(f,l,e,p)),logout:()=>{localStorage.removeItem(TK);localStorage.removeItem(UK);setUser(null)}}),[user]);return <C.Provider value={value}>{children}</C.Provider>}
export function useAuth(){const v=useContext(C);if(!v)throw new Error("AuthProvider missing");return v}
