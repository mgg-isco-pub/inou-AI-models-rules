import { InjectionToken, inject } from "@angular/core";
import { ModelRulesService } from "../interfaces/ModelRulesService";
import { ConfigService } from "./ConfigService";
import { InMemoryService } from "./InMemoryService";
import { HttpModelRulesService } from "./HttpModelRulesService";

/* Inject this instead of a concrete class; ConfigService.useMockData picks the implementation */
export const ModelRulesServiceToken = new InjectionToken<ModelRulesService>('ModelRulesService', {
    providedIn: 'root',
    factory: () => inject(ConfigService).useMockData ? inject(InMemoryService) : inject(HttpModelRulesService)
});
