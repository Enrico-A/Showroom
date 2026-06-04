import { Brand } from './brand.model';
import { Category } from './category.model';
import { MotorcycleImage } from './motorcycle-image.model';

export interface Motorcycle {
  readonly id: string;
  readonly brand: Brand;
  readonly category: Category;
  readonly modelName: string;
  readonly version: string | null;
  readonly modelYear: number;
  readonly price: number | null;
  readonly availabilityStatus: string;
  readonly condition: string;
  readonly images: readonly MotorcycleImage[];
}
