import { HttpClient } from "@angular/common/http";
import { Service, inject } from "@angular/core";
import { Router } from "@angular/router";
import { firstValueFrom } from "rxjs";
import AppAuthRequest from "@dtos/auth.request";
import AppAuthResponse from "@dtos/auth.response";

@Service()
export default class AppAuthService {
    private readonly http = inject(HttpClient);
    private readonly router = inject(Router);

    async signin(request: AppAuthRequest): Promise<void> {
        const response = await firstValueFrom(this.http.post<AppAuthResponse>("/api/auth", request));
        localStorage.setItem("token", response.token);
        await this.router.navigateByUrl("/main/home");
    }

    signout(): void {
        localStorage.clear();
        this.router.navigateByUrl("/");
    }

    token(): string | null {
        return localStorage.getItem("token");
    }

    authenticated(): boolean {
        return Boolean(this.token());
    }
}
