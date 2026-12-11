import { Service } from '@angular/core';

@Service()
export class Calculator {
    add(){
        return 3+4;
    }
    sub(){
        return 3-4;
    }
    mul(){
        return 3*4;
    }
    div(){
        return 3/4;
    }
}
