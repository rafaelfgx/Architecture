import { Component } from "@angular/core";
import AppInputComponent from "@components/input/input.component";

@Component({
    selector: "app-input-text",
    templateUrl: "./input.component.html"
})
export default class AppInputTextComponent extends AppInputComponent {
    override readonly type = "text";
}
