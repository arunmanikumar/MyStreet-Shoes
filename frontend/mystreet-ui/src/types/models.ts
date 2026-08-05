export interface AuthUser { userId:string; firstName:string; lastName:string; email:string; isAdmin:boolean }
export interface AuthResponse extends AuthUser { token:string }
export interface Product { id:string; name:string; brand:string; description:string; price:number; imageUrl:string; sizes:string[]; stockQty:number }
export interface ProductInput { name:string; brand:string; description:string; price:number; imageUrl:string; sizesCsv:string; stockQty:number }
export interface CartItem { product:Product; size:string; quantity:number }
export interface OrderItem { productId:string; productName:string; size:string; quantity:number; price:number }
export interface Order { id:string; shippingAddress:string; paymentMethod:string; status:string; totalAmount:number; createdAt:string; items:OrderItem[] }
