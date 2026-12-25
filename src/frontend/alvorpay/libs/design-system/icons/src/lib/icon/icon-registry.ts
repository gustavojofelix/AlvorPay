// eslint-disable-next-line @typescript-eslint/triple-slash-reference -- nothing else loads this declaration
/// <reference path="./lucide-icons.d.ts" />
import type { IconNode } from 'lucide';
import ArrowLeftRight from 'lucide/dist/esm/icons/arrow-left-right.mjs';
import Ban from 'lucide/dist/esm/icons/ban.mjs';
import Bell from 'lucide/dist/esm/icons/bell.mjs';
import BookOpen from 'lucide/dist/esm/icons/book-open.mjs';
import Boxes from 'lucide/dist/esm/icons/boxes.mjs';
import Braces from 'lucide/dist/esm/icons/braces.mjs';
import Building from 'lucide/dist/esm/icons/building.mjs';
import ChartColumn from 'lucide/dist/esm/icons/chart-column.mjs';
import Check from 'lucide/dist/esm/icons/check.mjs';
import ChevronDown from 'lucide/dist/esm/icons/chevron-down.mjs';
import ChevronLeft from 'lucide/dist/esm/icons/chevron-left.mjs';
import ChevronRight from 'lucide/dist/esm/icons/chevron-right.mjs';
import CircleCheck from 'lucide/dist/esm/icons/circle-check.mjs';
import CirclePlay from 'lucide/dist/esm/icons/circle-play.mjs';
import CircleX from 'lucide/dist/esm/icons/circle-x.mjs';
import Clock from 'lucide/dist/esm/icons/clock.mjs';
import CloudOff from 'lucide/dist/esm/icons/cloud-off.mjs';
import Copy from 'lucide/dist/esm/icons/copy.mjs';
import CreditCard from 'lucide/dist/esm/icons/credit-card.mjs';
import Ellipsis from 'lucide/dist/esm/icons/ellipsis.mjs';
import Eye from 'lucide/dist/esm/icons/eye.mjs';
import EyeOff from 'lucide/dist/esm/icons/eye-off.mjs';
import FileClock from 'lucide/dist/esm/icons/file-clock.mjs';
import Flag from 'lucide/dist/esm/icons/flag.mjs';
import FlaskConical from 'lucide/dist/esm/icons/flask-conical.mjs';
import Hammer from 'lucide/dist/esm/icons/hammer.mjs';
import Inbox from 'lucide/dist/esm/icons/inbox.mjs';
import Info from 'lucide/dist/esm/icons/info.mjs';
import KeyRound from 'lucide/dist/esm/icons/key-round.mjs';
import Languages from 'lucide/dist/esm/icons/languages.mjs';
import LayoutDashboard from 'lucide/dist/esm/icons/layout-dashboard.mjs';
import LoaderCircle from 'lucide/dist/esm/icons/loader-circle.mjs';
import Lock from 'lucide/dist/esm/icons/lock.mjs';
import LogIn from 'lucide/dist/esm/icons/log-in.mjs';
import LogOut from 'lucide/dist/esm/icons/log-out.mjs';
import Menu from 'lucide/dist/esm/icons/menu.mjs';
import Monitor from 'lucide/dist/esm/icons/monitor.mjs';
import Moon from 'lucide/dist/esm/icons/moon.mjs';
import Plug from 'lucide/dist/esm/icons/plug.mjs';
import Receipt from 'lucide/dist/esm/icons/receipt.mjs';
import RefreshCw from 'lucide/dist/esm/icons/refresh-cw.mjs';
import Rocket from 'lucide/dist/esm/icons/rocket.mjs';
import Scale from 'lucide/dist/esm/icons/scale.mjs';
import ScrollText from 'lucide/dist/esm/icons/scroll-text.mjs';
import Search from 'lucide/dist/esm/icons/search.mjs';
import Settings from 'lucide/dist/esm/icons/settings.mjs';
import ShieldCheck from 'lucide/dist/esm/icons/shield-check.mjs';
import Store from 'lucide/dist/esm/icons/store.mjs';
import Sun from 'lucide/dist/esm/icons/sun.mjs';
import TimerOff from 'lucide/dist/esm/icons/timer-off.mjs';
import TriangleExclamationPoint from 'lucide/dist/esm/icons/triangle-exclamation-point.mjs';
import Undo2 from 'lucide/dist/esm/icons/undo-2.mjs';
import Users from 'lucide/dist/esm/icons/users.mjs';
import Webhook from 'lucide/dist/esm/icons/webhook.mjs';
import X from 'lucide/dist/esm/icons/x.mjs';

// One file per icon: the index of the package opens all 1,700 of them in every build and test run.

/** Names describe the meaning, so that a drawing can change in one place. */
export const ICONS = {
  account: Building,
  apiKey: KeyRound,
  apiReference: Braces,
  applications: Boxes,
  audit: FileClock,
  authentication: ShieldCheck,
  billing: Receipt,
  cancelled: Ban,
  check: Check,
  chevronDown: ChevronDown,
  chevronLeft: ChevronLeft,
  chevronRight: ChevronRight,
  close: X,
  copy: Copy,
  dashboard: LayoutDashboard,
  demonstration: FlaskConical,
  documentation: BookOpen,
  empty: Inbox,
  error: CircleX,
  expired: TimerOff,
  forbidden: Lock,
  hide: EyeOff,
  info: Info,
  language: Languages,
  loading: LoaderCircle,
  logs: ScrollText,
  menu: Menu,
  merchants: Store,
  more: Ellipsis,
  notifications: Bell,
  offline: CloudOff,
  payments: CreditCard,
  planned: Hammer,
  providers: Plug,
  quickstart: Rocket,
  reconciliation: Scale,
  refresh: RefreshCw,
  refunds: Undo2,
  reports: ChartColumn,
  reviews: Flag,
  sandbox: FlaskConical,
  search: Search,
  settings: Settings,
  show: Eye,
  signIn: LogIn,
  signOut: LogOut,
  success: CircleCheck,
  team: Users,
  test: CirclePlay,
  themeDark: Moon,
  themeLight: Sun,
  themeSystem: Monitor,
  transactions: ArrowLeftRight,
  waiting: Clock,
  warning: TriangleExclamationPoint,
  webhooks: Webhook,
} as const satisfies Record<string, IconNode>;

export type IconName = keyof typeof ICONS;
