import { Service } from "@angular/core";

declare let UIkit: any;

@Service()
export default class AppModalService {
    alert(message: string): Promise<void> {
        return UIkit.modal.alert(message);
    }
}
