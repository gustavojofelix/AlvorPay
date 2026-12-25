import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import {
  Alert,
  Avatar,
  Badge,
  Button,
  Card,
  Cell,
  Checkbox,
  CodeBlock,
  ConfirmDialog,
  DataTable,
  DatePicker,
  EmptyState,
  Field,
  IconButton,
  Input,
  Menu,
  MenuItem,
  Pagination,
  PasswordInput,
  RadioGroup,
  SearchInput,
  Select,
  Skeleton,
  StatCard,
  Tabs,
  Toaster,
  Toggle,
  Tone,
  Tooltip,
} from '@alvorpay/design-system/components';
import { PageContainer, PageHeader } from '@alvorpay/design-system/layouts';
import { usePageTitle } from '@alvorpay/shared/services';
import { PreferencesMenu } from '@alvorpay/shared/ui';

/**
 * Every component on one page, for developers. Only development and test builds include it,
 * so its texts are not translated.
 */
@Component({
  selector: 'dg-gallery-page',
  imports: [
    Alert,
    Avatar,
    Badge,
    Button,
    Card,
    Cell,
    Checkbox,
    CodeBlock,
    ConfirmDialog,
    DataTable,
    DatePicker,
    EmptyState,
    Field,
    IconButton,
    Input,
    Menu,
    MenuItem,
    PageContainer,
    PageHeader,
    Pagination,
    PasswordInput,
    PreferencesMenu,
    RadioGroup,
    SearchInput,
    Select,
    Skeleton,
    StatCard,
    Tabs,
    Toggle,
    Tooltip,
  ],
  templateUrl: './gallery.html',
  styleUrl: './gallery.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class GalleryPage {
  protected readonly code = '{\n  "amount": 15000,\n  "currency": "MZN"\n}';
  protected readonly toaster = inject(Toaster);
  protected readonly tones: readonly Tone[] = ['neutral', 'info', 'success', 'warning', 'danger'];
  protected readonly colours = [
    'primary',
    'primary-soft',
    'secondary',
    'background',
    'surface',
    'surface-sunken',
    'border',
    'text',
    'text-muted',
    'chart-1',
  ];
  protected readonly options = [
    { value: 'a', label: 'Loja online' },
    { value: 'b', label: 'Aplicação móvel', hint: 'Android e iOS' },
  ];
  protected readonly rows = [
    { id: '1', reference: 'FT-1042', amount: '1 250,00 MZN' },
    { id: '2', reference: 'FT-1043', amount: '980,50 MZN' },
  ];
  protected readonly columns = [
    { key: 'reference', heading: 'Referência' },
    { key: 'amount', heading: 'Valor', numeric: true },
  ];
  protected readonly tab = signal('a');
  protected readonly confirming = signal(false);

  constructor() {
    usePageTitle(() => 'Design system');
  }

  protected confirm(): void {
    this.confirming.set(false);
    this.toaster.show('Chave revogada.');
  }
}
