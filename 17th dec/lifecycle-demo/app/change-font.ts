import { Directive, signal, input } from '@angular/core';

@Directive({
  selector: '[appChangeFont]',
  host: {
    '(mouseenter)': 'isHovered.set(true)',
    '(mouseleave)': 'isHovered.set(false)',
    '[style.fontSize]': 'isHovered() ? appChangeFont() : null'
  }
})
export class ChangeFont {

  appChangeFont = input('20px');

  isHovered = signal(false);

}