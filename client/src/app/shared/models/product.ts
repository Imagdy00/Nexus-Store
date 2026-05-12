export interface Product {
    id: number;
    name: string;
    description: string;
    price: number;
    pictureUrl: string;
    brandName: string;
    categoryName: string;
}

export interface Pagination<T> {
    pageIndex: number;
    pageSize: number;
    count: number;
    data: T;
}

export interface ProductFormValues {
    name: string;
    description: string;
    price: number;
    picture: File | null;
    brandId: number;
    categoryId: number;
}
